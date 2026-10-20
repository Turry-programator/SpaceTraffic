using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;

namespace SpaceTraffic;

public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var scenario = "default";
            if (desktop.Args != null && desktop.Args.Length > 0)
            {
                scenario = desktop.Args[0];
            }

            desktop.MainWindow = new MainWindow(scenario);
        }

        base.OnFrameworkInitializationCompleted();
    }
}