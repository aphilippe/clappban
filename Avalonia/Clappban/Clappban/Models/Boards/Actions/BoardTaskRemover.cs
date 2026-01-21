using System;
using System.IO.Abstractions;
using System.Linq;
using DynamicData;

namespace Clappban.Models.Boards.Actions;

public interface IBoardTaskRemover
{
    public void Remove(Task task);
}

public class BoardTaskRemover : IBoardTaskRemover
{
    private Board _board;
    private readonly IBoardTaskFinder _boardTaskFinder;
    private readonly IBoardRepository _repository;
    private readonly IFileSystem _fileSystem;

    public BoardTaskRemover(Board board, IBoardTaskFinder boardTaskFinder, IBoardRepository repository, IFileSystem  fileSystem)
    {
        _board = board;
        _boardTaskFinder = boardTaskFinder;
        _repository = repository;
        _fileSystem = fileSystem;
    }

    public void Remove(Task task)
    {
        var column = _boardTaskFinder.Find(task);
        if ( column == null)
        {
            throw new TaskNotFoundException();
        }

        column.RemoveTask(task);

        if (!string.IsNullOrEmpty(task.FilePath))
        {
            _fileSystem.File.Delete(task.FilePath);
        }

        _repository.UpdateBoardAsync(_board);
    }
}

public class TaskNotFoundException : Exception
{
    
}