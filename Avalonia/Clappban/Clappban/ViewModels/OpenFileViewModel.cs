using System;
using System.IO;
using System.Windows.Input;
using Avalonia.Platform.Storage;
using Clappban.InjectionDependency;
using Clappban.Models.Boards;
using Clappban.Navigation.Navigators;
using ReactiveUI;
using Splat;
using Task = System.Threading.Tasks.Task;

namespace Clappban.ViewModels;

public class OpenFileViewModel : ViewModelBase
{
    private readonly IBoardRepository _boardRepository;
    private readonly INavigator<Board> _boardOpenedNavigator;

    public OpenFileViewModel(IBoardRepository boardRepository, INavigator<Board> boardOpenedNavigator, FileInfo? initialFile)
    {
        _boardRepository = boardRepository;
        _boardOpenedNavigator = boardOpenedNavigator;

        if (initialFile != null && File.Exists(initialFile.FullName))
        {
            ReadInitialeFileCommand = ReactiveCommand.CreateFromTask(() => OpenFileAsync(initialFile.FullName));
        }
        
        ReadFileCommand = ReactiveCommand.CreateFromTask<IStorageFile>(file => OpenFileAsync(file.Path.LocalPath));
    }

    private async Task OpenFileAsync(string filePath)
    {
        var board = await _boardRepository.OpenAsync(filePath);
        
        if (board == null) return;
        
        _boardOpenedNavigator.Navigate(board);
    }

    public ICommand ReadInitialeFileCommand { get; }
    
    public ICommand ReadFileCommand { get; }
}