using Clappban.Models.Boards;
using Clappban.Models.Boards.Actions;
using NUnit.Framework;

namespace Clappban.Tests.Models.Boards.Actions;

[TestFixture]
[TestOf(typeof(BoardTaskFinder))]
public class BoardTaskFinderTests
{
    [Test]
    public void Test_Find_WhenTaskIsNotInBoard_ShouldReturnNull()
    {
        Task taskNotInBoard = new Task("titre", "", ""); 
        
        Task task = new Task("titre", "", "");
        Column column = new Column("name", new []{ task });
        Board board = new Board("name", new []{ column }, "");
        var finder = new BoardTaskFinder(board);
        
        var result = finder.Find(taskNotInBoard);
        
        Assert.That(result, Is.Null);
    }

    [Test]
    public void Test_Find_WhenTaskIsInBoard_ShouldReturnTheColumn()
    {
        Task task = new Task("titre", "", "");
        Column column = new Column("name", new []{ task });
        Board board = new Board("name", new []{ column }, "");
        var finder = new BoardTaskFinder(board);
        var result = finder.Find(task);
        Assert.That(result, Is.EqualTo(column));
    }
}