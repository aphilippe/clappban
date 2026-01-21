using System.Collections.Generic;
using System.Linq;
using Avalonia.Platform.Storage;

namespace Clappban.Models.Boards;

public class Board
{
    private readonly List<Column> _columns;
    public Board(string name, IEnumerable<Column> columns, string filePath)
    {
        Name = name;
        _columns = columns.ToList();
        FilePath = filePath;
    }

    public string Name { get; }
    public IEnumerable<Column> Columns => _columns;
    public string FilePath { get; }
}

public class Column
{
    private readonly List<Task> _tasks;
    public string Title { get; }

    public IEnumerable<Task> Tasks => _tasks;

    public Column(string title, IEnumerable<Task> tasks)
    {
        Title = title;
        _tasks = tasks.ToList();
    }

    public void RemoveTask(Task task)
    {
        _tasks.Remove(task);
    }
}

public class Task
{
    public string Title { get; }
    public string FilePath { get; set; }
    public string Metadata { get; set; }

    public Task(string title, string filePath, string metadata)
    {
        Title = title;
        FilePath = filePath;
        Metadata = metadata;
    }
}