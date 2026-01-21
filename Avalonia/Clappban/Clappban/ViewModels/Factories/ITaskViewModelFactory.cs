using System.IO.Abstractions;
using Clappban.Models.Boards;
using Clappban.Models.Boards.Actions;
using Clappban.Navigation;
using Clappban.Navigation.Navigators;
using Clappban.Utils.IdGenerators;
using Clappban.ViewModels.Factories.EditFileViewModel;
using TaskEditFileViewModelFactory = Clappban.ViewModels.Factories.EditFileViewModel.TaskEditFileViewModelFactory;

namespace Clappban.ViewModels.Factories;

public interface ITaskViewModelFactory
{
    TaskViewModel Create(Task task, Board board);
}

public class TaskViewModelFactory : ITaskViewModelFactory
{
    private readonly IViewModelPresenter _viewModelPresenter;
    private readonly INavigator _finishEditingNavigator;
    private readonly IBoardRepository _boardRepository;
    private readonly IFileSystem _fileSystem;

    public TaskViewModelFactory(IViewModelPresenter viewModelPresenter, INavigator finishEditingNavigator, IBoardRepository boardRepository, IFileSystem fileSystem)
    {
        _viewModelPresenter = viewModelPresenter;
        _finishEditingNavigator = finishEditingNavigator;
        _boardRepository = boardRepository;
        _fileSystem = fileSystem;
    }

    public TaskViewModel Create(Task task, Board board)
    {
        var editFileViewModelFactory = new TaskEditFileViewModelFactory(_finishEditingNavigator,
            new FileSystem(), new TaskFilePathGenerator(board, new GuidGenerator()));
        var editNavigator = new ParameterNavigator<Task, ViewModels.EditFileViewModel>(_viewModelPresenter, t => editFileViewModelFactory.Create(t, board));

        var taskFinder = new BoardTaskFinder(board);
        
        var boardRemover = new BoardTaskRemover(board, taskFinder, _boardRepository, _fileSystem);
        
        var deleteNavigator =
            new ParameterNavigator<Task, ViewModels.DeleteTaskViewModel>(_viewModelPresenter,
                t => new DeleteTaskViewModel(task, boardRemover, _finishEditingNavigator));
        
        return new TaskViewModel(task, board, editNavigator, deleteNavigator);
    }
}