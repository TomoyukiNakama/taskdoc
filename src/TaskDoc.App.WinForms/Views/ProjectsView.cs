using System.Collections.Specialized;
using System.ComponentModel;
using TaskDoc.Client.ViewModels;

namespace TaskDoc.WinFormsApp.Views;

/// <summary>The project list, with a button that creates a project.</summary>
public partial class ProjectsView : ViewBase
{
    private readonly ProjectsViewModel _vm;
    private readonly BindingList<ProjectRow> _rows = [];

    /// <summary>True while the grid is being updated from the view model (its selection events are ignored then).</summary>
    private bool _syncing;

    public ProjectsView(ProjectsViewModel vm)
    {
        _vm = vm;
        InitializeComponent();
        Ui.FadeWhenDisabled(RefreshButton, NewProjectButton);

        // Not shown in the designer's property grid, so set here.
        ProjectList.AutoGenerateColumns = false;
        ProjectList.DataSource = _rows;

        Bind.Label(ErrorBar, vm, nameof(vm.ErrorMessage), () => vm.ErrorMessage);
        Bind.Watch(vm, () => ErrorBar.Visible = errorSpacer.Visible = vm.HasError, nameof(vm.HasError));
        Bind.Watch(vm, () =>
        {
            EmptyLabel.Visible = vm.IsEmpty;
            ProjectList.Visible = !vm.IsEmpty;
        }, nameof(vm.IsEmpty));
        Bind.Command(RefreshButton, vm.LoadCommand);
        Bind.Command(NewProjectButton, vm.NewProjectCommand);

        // Rows follow vm.Projects; the selection is kept in sync both ways.
        NotifyCollectionChangedEventHandler projectsChanged = (_, _) => SyncRows();
        Bind.On(projectsChanged, h => vm.Projects.CollectionChanged += h, h => vm.Projects.CollectionChanged -= h);
        SyncRows();
        Bind.Watch(vm, SyncSelection, nameof(vm.SelectedProject));
        Bind.On<EventHandler>((_, _) =>
        {
            if (!_syncing)
            {
                vm.SelectedProject = ProjectList.CurrentRow?.DataBoundItem as ProjectRow;
            }
        }, h => ProjectList.SelectionChanged += h, h => ProjectList.SelectionChanged -= h);
    }

    private void SyncRows()
    {
        _syncing = true;
        try
        {
            _rows.RaiseListChangedEvents = false;
            _rows.Clear();
            foreach (var project in _vm.Projects)
            {
                _rows.Add(project);
            }

            _rows.RaiseListChangedEvents = true;
            _rows.ResetBindings();
        }
        finally
        {
            _syncing = false;
        }

        SyncSelection();
    }

    private void SyncSelection()
    {
        _syncing = true;
        try
        {
            var index = _vm.SelectedProject is { } selected ? _rows.IndexOf(selected) : -1;
            if (index < 0)
            {
                ProjectList.ClearSelection();
                ProjectList.CurrentCell = null;
            }
            else
            {
                ProjectList.CurrentCell = ProjectList.Rows[index].Cells[0];
                ProjectList.Rows[index].Selected = true;
            }
        }
        finally
        {
            _syncing = false;
        }
    }
}
