using System.Windows.Input;
using Clappban.Models.Boards;
using Clappban.Models.Boards.Actions;
using Clappban.Navigation.Navigators;
using ReactiveUI;

namespace Clappban.ViewModels;

public class DeleteTaskViewModel : ViewModelBase
{
    private readonly INavigator _finishNavigator;
    public DeleteTaskViewModel(Task task, IBoardTaskRemover boardTaskRemover, INavigator finishNavigator)
    {
        _finishNavigator = finishNavigator;
        var taskToRemove = task;
        var taskRemover = boardTaskRemover;
        DeleteTaskCommand = ReactiveCommand.Create(() =>
        {
            taskRemover.Remove(taskToRemove);
            _finishNavigator.Navigate();
        });

        CancelTaskCommand = ReactiveCommand.Create(() =>
            {
                _finishNavigator.Navigate();
            }
        );
    }

    public ICommand DeleteTaskCommand { get; }
    public ICommand CancelTaskCommand { get; }
}