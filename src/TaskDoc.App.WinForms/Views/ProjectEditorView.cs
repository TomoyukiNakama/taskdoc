using TaskDoc.Client.ViewModels;

namespace TaskDoc.WinFormsApp.Views;

/// <summary>Create a project. Shown in a modal dialog (WinFormsDialogService).</summary>
public partial class ProjectEditorView : ViewBase
{
    public ProjectEditorView(ProjectEditorViewModel vm)
    {
        InitializeComponent();
        Ui.FadeWhenDisabled(CancelButton, SaveButton);

        TitleLabel.Text = vm.Title;

        Bind.Text(NameBox, vm, nameof(vm.Name), () => vm.Name, v => vm.Name = v);
        Bind.Text(DescriptionBox, vm, nameof(vm.Description), () => vm.Description, v => vm.Description = v);
        Bind.Label(ErrorBar, vm, nameof(vm.ErrorMessage), () => vm.ErrorMessage);
        Bind.Visible(ErrorBar, vm, nameof(vm.HasError), () => vm.HasError);
        Bind.Command(CancelButton, vm.CancelCommand);
        Bind.Command(SaveButton, vm.SaveCommand, busyText: "作成中…");

        // Enter in the description starts a new line, so it only saves from the name.
        Bind.EnterExecutes(vm.SaveCommand, NameBox);
    }

    public override Control InitialFocus => NameBox;
}
