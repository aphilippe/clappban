using System.Collections.Generic;
using System.IO.Abstractions;
using System.Linq;
using Clappban.Models.Boards;
using Clappban.Models.Boards.Actions;
using Moq;
using NUnit.Framework;

namespace Clappban.Tests.Models.Boards.Actions;

[TestFixture]
[TestOf(typeof(BoardTaskRemover))]
public class BoardTaskRemoverTests
{
    [Test]
    public void Test_Remove_IfBoardDoNotContainTask_ThrowsException()
    {
        var board = new Board("name", Enumerable.Empty<Column>(), "filePath");
        var task = new Task("title", "filePath", "metadata");

        var taskFinder = Mock.Of<IBoardTaskFinder>();
        Mock.Get(taskFinder).Setup(x => x.Find(It.IsAny<Task>())).Returns((Column)null);
        
        var repository = Mock.Of<IBoardRepository>();
        
        var fileSystem = Mock.Of<IFileSystem>();
        
        var remover = new BoardTaskRemover(board, taskFinder, repository, fileSystem);
        Assert.Throws<TaskNotFoundException>(() => { remover.Remove(task); });
    }

    [Test]
    public void Test_Remove_IfBoardContainsTaskAndTaskDoesNotHaveFile_RemoveTaskFromBoard()
    {
        var task = new Task("title", "", "metadata");
        var column = new Column("title", new List<Task> { task });
        var board = new Board("title", new List<Column> { column }, "filepath");
        
        var taskFinder = Mock.Of<IBoardTaskFinder>();
        Mock.Get(taskFinder).Setup(x => x.Find(It.IsAny<Task>())).Returns(column);
        
        var repository = Mock.Of<IBoardRepository>();
        
        var fileSystem = Mock.Of<IFileSystem>();
        
        var remover = new BoardTaskRemover(board, taskFinder, repository, fileSystem);
        remover.Remove(task);
        
        Assert.That(board.FilePath, Is.EqualTo(board.FilePath));
        Assert.That(board.Name, Is.EqualTo(board.Name));
        Assert.That(board.Columns, Is.EquivalentTo(new List<Column> { column }));
        Assert.That(column.Tasks, Is.Empty);
    }

    [Test]
    public void Test_Remove_IfTaskIsAssociatedToAFile_ShouldDeleteTheFile()
    {
        var task = new Task("title", "filePath", "metadata");
        var column = new Column("title", new List<Task> { task });
        var board = new Board("title", new List<Column> { column }, "filepath");
        
        var taskFinder = Mock.Of<IBoardTaskFinder>();
        Mock.Get(taskFinder).Setup(x => x.Find(It.IsAny<Task>())).Returns(column);

        var  repository = Mock.Of<IBoardRepository>();
        
        var fileSystem = Mock.Of<IFileSystem>();
        Mock.Get(fileSystem).Setup(x => x.File.Delete(It.IsAny<string>()));
        
        var remover = new BoardTaskRemover(board, taskFinder, repository, fileSystem);
        remover.Remove(task);
        
        Mock.Get(fileSystem).Verify(x => x.File.Delete(task.FilePath), Times.Once);
        
        Assert.That(board.FilePath, Is.EqualTo(board.FilePath));
        Assert.That(board.Name, Is.EqualTo(board.Name));
        Assert.That(board.Columns, Is.EquivalentTo(new List<Column> { column }));
        Assert.That(column.Tasks, Is.Empty);
    }
}