using Avalonia;
using Avalonia.ReactiveUI;
using System;
using System.CommandLine;
using System.CommandLine.Parsing;
using System.IO;
using Clappban.InjectionDependency;
using Projektanker.Icons.Avalonia;
using Projektanker.Icons.Avalonia.FontAwesome;
using Splat;

namespace Clappban;

sealed class Program
{
    // Initialization code. Don't use any Avalonia, third-party APIs or any
    // SynchronizationContext-reliant code before AppMain is called: things aren't initialized
    // yet and stuff might break.
    [STAThread]
    public static void Main(string[] args)
    {
        var rootCommand = new RootCommand();
        var fileOption = new Option<FileInfo>("--file")
        {
            Description = "The kbn file to open."
        };
        
        rootCommand.Add(fileOption);
        var argParseResult = rootCommand.Parse(args);
        argParseResult.Invoke();
        var initialFile = argParseResult.GetValue(fileOption);
        
        if (argParseResult.Errors.Count > 0)
        {
            return;
        }
        
        Bootstrapper.Register(Locator.CurrentMutable, Locator.Current, initialFile);
        BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
    }

    // Avalonia configuration, don't remove; also used by visual designer.
    public static AppBuilder BuildAvaloniaApp()
    {
        IconProvider.Current.Register<FontAwesomeIconProvider>();
        
        return AppBuilder.Configure<App>()
            .UsePlatformDetect()
            .WithInterFont()
            .LogToTrace()
            .UseReactiveUI();
    }
}