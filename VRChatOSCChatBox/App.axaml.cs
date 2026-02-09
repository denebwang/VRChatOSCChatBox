using System;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Data.Core;
using Avalonia.Data.Core.Plugins;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Avalonia.Styling;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using VRChatOSCChatBox.Utilities;
using VRChatOSCChatBox.ViewModels;
using VRChatOSCChatBox.Views;

namespace VRChatOSCChatBox;

public partial class App : Application
{
    public new static App Current => (App)Application.Current!;
    public static ViewLocator ViewLocator => Current.Host.Services.GetRequiredService<ViewLocator>();
    private IHost? host;
    public IHost Host => host ?? throw new NullReferenceException();

    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            // Avoid duplicate validations from both Avalonia and the CommunityToolkit. 
            // More info: https://docs.avaloniaui.net/docs/guides/development-guides/data-validation#manage-validationplugins
            DisableAvaloniaDataAnnotationValidation();
            host = BuildHosting(desktop.Args ?? []);
            host.Start();
            var style = new Style(x => x.OfType<ContentControl>())
            {
                Setters = { new Setter(ContentControl.ContentTemplateProperty, ViewLocator) },
            };
            Styles.Add(style);
            var window = Host.Services.GetRequiredService<MainWindow>();
            desktop.MainWindow = window;
        }

        base.OnFrameworkInitializationCompleted();
    }

    private void DisableAvaloniaDataAnnotationValidation()
    {
        // Get an array of plugins to remove
        var dataValidationPluginsToRemove =
            BindingPlugins.DataValidators.OfType<DataAnnotationsValidationPlugin>().ToArray();

        // remove each entry found
        foreach (var plugin in dataValidationPluginsToRemove)
        {
            BindingPlugins.DataValidators.Remove(plugin);
        }
    }

    private static IHost BuildHosting(string[] args)
    {
        var builder = Microsoft.Extensions.Hosting.Host.CreateDefaultBuilder(args);
        builder.UseConsoleLifetime()
            // .ConfigureLogging(GuiLoggingInit.ConfigureCustomSerilogWithGuiLogging)
            .ConfigureAppConfiguration((ctx, config) => {  })
            .ConfigureServices(services =>
                {
                    services.AddSingleton<ApplicationMetadata>();
                    services.AddSingleton<ViewLocator>();
                    services.AddSingleton<MainWindowViewModel>();
                    services.AddSingleton<MainWindow>(sp => new MainWindow
                        { DataContext = sp.GetRequiredService<MainWindowViewModel>() }
                    );
                }
            );
        return builder.Build();
    }
}
