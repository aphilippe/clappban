using System;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using Avalonia.Interactivity;
using Clappban.Kbn.Readers;
using Clappban.Kbn.Serializers;
using Clappban.Kbn.Serializers.SectionExtractors;
using Clappban.Models.Boards.Serialization;

namespace Clappban.Models.Boards;

public interface IBoardRepository
{
    Task<Board?> OpenAsync(string filePath);
    System.Threading.Tasks.Task UpdateBoardAsync(Board board);
}

public class BoardRepository : IBoardRepository
{
    private Board? _currentBoard;

    public Board? CurrentBoard
    {
        get => _currentBoard;
        set
        {
            _currentBoard = value;
            CurrentBoardChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    public event EventHandler? CurrentBoardChanged;

    public async Task<Board?> OpenAsync(string filePath)
    {
        using var streamReader = new StreamReader(filePath);
        
        var boardBuilder = new BoardKbnBuilder(filePath);
        
        KbnFileReader.Read(streamReader, boardBuilder);

        var board = boardBuilder.Build();
        return board;
    }

    public async System.Threading.Tasks.Task UpdateBoardAsync(Board board)
    {
        var boardInfoExtractor = new BoardKbnInfoExtractor();
        var selector = new SimpleKbnSectionInfoExtractorSelector<Column>(c => new ColumnKbnSectionInfoExtractor(c, new TaskSerializer(Path.GetDirectoryName(board.FilePath))));
        var boardKbnSerializer = new KbnSerializer<Board>(boardInfoExtractor, selector);
        var boardString = boardKbnSerializer.Serialize(board);

        var stream = new FileStream(board.FilePath, FileMode.Create);
        await using var streamWriter = new StreamWriter(stream, Encoding.UTF8);
        await streamWriter.WriteAsync(boardString);
    }
}