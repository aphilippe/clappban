using System.Linq;

namespace Clappban.Models.Boards.Actions;

public interface IBoardTaskFinder
{
    Column? Find(Task task);
}

public class BoardTaskFinder : IBoardTaskFinder
{
    private readonly Board _board;

    public BoardTaskFinder(Board board)
    {
        _board = board;
    }

    public Column? Find(Task task)
    {
        var column = _board.Columns.FirstOrDefault(x => x.Tasks.Contains(task));
        
        return column;
    }
}