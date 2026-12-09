using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TaskDoc.Client.Services;

namespace TaskDoc.Client.ViewModels;

/// <summary>
/// The project list, and creating a project from it.
/// Only the Windows Forms app has a view for it so far (see ViewMappingTests).
/// </summary>
public partial class ProjectsViewModel(ITaskDocApi api, IDialogService dialogs, Notifier notifier) : ViewModelBase
{
    public ObservableCollection<ProjectRow> Projects { get; } = [];

    [ObservableProperty]
    private ProjectRow? _selectedProject;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasError))]
    private string? _errorMessage;

    public bool HasError => !string.IsNullOrEmpty(ErrorMessage);

    /// <summary>True once the list has loaded and it is empty (the view shows a hint instead of an empty table).</summary>
    [ObservableProperty]
    private bool _isEmpty;

    [RelayCommand]
    private async Task LoadAsync(CancellationToken ct) => await ReloadAsync(selectId: SelectedProject?.Id, ct);

    /// <summary>Opens the dialog that creates a project; the list then reloads with the new project selected.</summary>
    [RelayCommand]
    private void NewProject()
    {
        ProjectEditorViewModel? editor = null;
        editor = new ProjectEditorViewModel(
            api,
            onSaved: async saved =>
            {
                dialogs.Close(editor!);
                await ReloadAsync(saved.Id, CancellationToken.None);
                notifier.Success($"プロジェクト「{saved.Name}」を作成しました。");
            },
            onClosed: () => dialogs.Close(editor!));

        dialogs.Show(editor, onClosed: () => { });
    }

    private async Task ReloadAsync(long? selectId, CancellationToken ct)
    {
        ErrorMessage = null;
        try
        {
            var projects = await api.GetProjectsAsync(ct);
            Projects.Clear();
            foreach (var project in projects)
            {
                Projects.Add(new ProjectRow(project));
            }

            IsEmpty = Projects.Count == 0;
            SelectedProject = Projects.FirstOrDefault(p => p.Id == selectId);
        }
        catch (Exception ex) when (ApiErrors.ToMessage(ex) is { } message)
        {
            ErrorMessage = message;
        }
    }
}
