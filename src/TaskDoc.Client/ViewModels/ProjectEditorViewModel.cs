using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TaskDoc.Client.Services;
using TaskDoc.Contracts.Projects;

namespace TaskDoc.Client.ViewModels;

/// <summary>
/// Create a project. Final validation happens in the API; its messages are shown here.
/// Only the Windows Forms app has a view for it so far (see ViewMappingTests).
/// </summary>
public partial class ProjectEditorViewModel : ViewModelBase
{
    private readonly ITaskDocApi _api;
    private readonly Func<ProjectDto, Task> _onSaved;
    private readonly Action _onClosed;

    /// <param name="onSaved">Awaited after a successful save, so the save button stays busy until it returns.</param>
    /// <param name="onClosed">Called when the dialog is cancelled.</param>
    public ProjectEditorViewModel(ITaskDocApi api, Func<ProjectDto, Task> onSaved, Action onClosed)
    {
        _api = api;
        _onSaved = onSaved;
        _onClosed = onClosed;
    }

    public string Title => "プロジェクトを作成";

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SaveCommand))]
    private string _name = "";

    [ObservableProperty]
    private string _description = "";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasError))]
    private string? _errorMessage;

    public bool HasError => !string.IsNullOrEmpty(ErrorMessage);

    private bool CanSave() => !string.IsNullOrWhiteSpace(Name);

    [RelayCommand(CanExecute = nameof(CanSave))]
    private async Task SaveAsync(CancellationToken ct)
    {
        ErrorMessage = null;
        try
        {
            var saved = await _api.CreateProjectAsync(
                new CreateProjectRequest(Name.Trim(), string.IsNullOrWhiteSpace(Description) ? null : Description.Trim()),
                ct);
            await _onSaved(saved);
        }
        catch (Exception ex) when (ApiErrors.ToMessage(ex) is { } message)
        {
            ErrorMessage = message;
        }
    }

    [RelayCommand]
    private void Cancel() => _onClosed();
}
