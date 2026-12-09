using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TaskDoc.Client.Services;
using TaskDoc.Contracts.Users;

namespace TaskDoc.Client.ViewModels;

/// <summary>
/// Signed-in shell: sidebar navigation and the current section.
/// Sections appear only to users who may use them (user management: admins; password change: system users).
/// </summary>
public partial class HomeViewModel : ViewModelBase
{
    public const string DashboardRoute = "dashboard";
    public const string ProjectsRoute = "projects";
    public const string UsersRoute = "users";
    public const string ChangePasswordRoute = "password";

    private readonly AuthSession _session;
    private readonly Func<DashboardViewModel> _createDashboard;
    private readonly Func<ProjectsViewModel> _createProjects;
    private readonly Func<UsersViewModel> _createUsers;
    private readonly Func<ChangePasswordViewModel> _createChangePassword;

    public HomeViewModel(
        AuthSession session,
        Func<DashboardViewModel> createDashboard,
        Func<ProjectsViewModel> createProjects,
        Func<UsersViewModel> createUsers,
        Func<ChangePasswordViewModel> createChangePassword)
    {
        _session = session;
        _createProjects = createProjects;
        _createDashboard = createDashboard;
        _createUsers = createUsers;
        _createChangePassword = createChangePassword;
        CurrentSection = createDashboard();
        CurrentRoute = DashboardRoute;
    }

    public string DisplayName => _session.CurrentUser?.DisplayName ?? "";

    public string UserName => _session.CurrentUser?.UserName ?? "";

    public string Initial => DisplayName.Length > 0 ? DisplayName[..1] : "?";

    public bool IsAdmin => _session.CurrentUser?.IsAdmin == true;

    /// <summary>AD users change their password in Active Directory, not here.</summary>
    public bool CanChangePassword => _session.CurrentUser?.AuthType == UserAuthType.Local;

    [ObservableProperty]
    private ViewModelBase _currentSection;

    /// <summary>Route of the current section; the sidebar highlights the matching item.</summary>
    [ObservableProperty]
    private string _currentRoute;

    /// <summary>Sidebar shows labels when expanded, icons only when collapsed.</summary>
    [ObservableProperty]
    private bool _isSidebarExpanded = true;

    public event EventHandler? SignedOut;

    [RelayCommand]
    private void ToggleSidebar() => IsSidebarExpanded = !IsSidebarExpanded;

    [RelayCommand]
    private void ShowDashboard()
    {
        if (CurrentSection is not DashboardViewModel)
        {
            Navigate(_createDashboard(), DashboardRoute);
        }
    }

    [RelayCommand]
    private void ShowUsers()
    {
        if (IsAdmin && CurrentSection is not UsersViewModel)
        {
            var users = _createUsers();
            Navigate(users, UsersRoute);
            users.LoadCommand.Execute(null);
        }
    }

    [RelayCommand]
    private void ShowChangePassword()
    {
        if (CanChangePassword && CurrentSection is not ChangePasswordViewModel)
        {
            Navigate(_createChangePassword(), ChangePasswordRoute);
        }
    }

    [RelayCommand]
    private void ShowProjects() => OpenProjects();

    /// <summary>Shows the project list and opens the dialog that creates a project on top of it.</summary>
    [RelayCommand]
    private void NewProject() => OpenProjects().NewProjectCommand.Execute(null);

    private ProjectsViewModel OpenProjects()
    {
        if (CurrentSection is ProjectsViewModel current)
        {
            return current;
        }

        var projects = _createProjects();
        Navigate(projects, ProjectsRoute);
        projects.LoadCommand.Execute(null);
        return projects;
    }

    [RelayCommand]
    private async Task SignOutAsync()
    {
        await _session.SignOutAsync();
        SignedOut?.Invoke(this, EventArgs.Empty);
    }

    private void Navigate(ViewModelBase section, string route)
    {
        CurrentSection = section;
        CurrentRoute = route;
    }
}
