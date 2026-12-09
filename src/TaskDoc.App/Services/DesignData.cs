using Microsoft.Extensions.DependencyInjection;

namespace TaskDoc.App.Services;

/// <summary>
/// Design-time data for the XAML previewer (referenced from <c>Design.DataContext</c>, which only applies in the
/// designer). The real app sets these DataContexts in <see cref="App.OnFrameworkInitializationCompleted"/>, which the
/// previewer never runs, so without this MainView renders as an empty background.
/// </summary>
public static class DesignData
{
    /// <summary>
    /// The same composition as the running app. Building it makes no network calls (the API clients only connect
    /// when used), and <see cref="TaskDoc.Client.ViewModels.MainViewModel"/> starts on the login page.
    /// </summary>
    public static MainViewContext MainViewContext { get; } =
        new ServiceCollection()
            .AddTaskDocAvaloniaApp(App.Options)
            .BuildServiceProvider()
            .GetRequiredService<MainViewContext>();
}
