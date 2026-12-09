#nullable disable

namespace TaskDoc.WinFormsApp.Views;

partial class ProjectsView
{
    #region Windows Form Designer generated code

    /// <summary>
    /// Required method for Designer support - do not modify
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        DataGridViewCellStyle headerStyle = new DataGridViewCellStyle();
        DataGridViewCellStyle cellStyle = new DataGridViewCellStyle();
        DataGridViewCellStyle nameStyle = new DataGridViewCellStyle();
        page = new Panel();
        ProjectList = new DataGridView();
        nameColumn = new DataGridViewTextBoxColumn();
        descriptionColumn = new DataGridViewTextBoxColumn();
        createdByColumn = new DataGridViewTextBoxColumn();
        createdAtColumn = new DataGridViewTextBoxColumn();
        EmptyLabel = new Label();
        errorSpacer = new Panel();
        ErrorBar = new Label();
        header = new Panel();
        titles = new FlowLayoutPanel();
        titleLabel = new Label();
        subtitleLabel = new Label();
        actions = new FlowLayoutPanel();
        RefreshButton = new Button();
        NewProjectButton = new Button();
        page.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)ProjectList).BeginInit();
        header.SuspendLayout();
        titles.SuspendLayout();
        actions.SuspendLayout();
        SuspendLayout();
        //
        // page
        //
        page.Controls.Add(ProjectList);
        page.Controls.Add(EmptyLabel);
        page.Controls.Add(errorSpacer);
        page.Controls.Add(ErrorBar);
        page.Controls.Add(header);
        page.Dock = DockStyle.Fill;
        page.Location = new Point(0, 0);
        page.Name = "page";
        page.Padding = new Padding(32, 24, 32, 24);
        page.Size = new Size(860, 600);
        page.TabIndex = 0;
        //
        // ProjectList
        //
        ProjectList.AllowUserToAddRows = false;
        ProjectList.AllowUserToDeleteRows = false;
        ProjectList.AllowUserToResizeRows = false;
        ProjectList.BackgroundColor = Color.White;
        ProjectList.BorderStyle = BorderStyle.FixedSingle;
        ProjectList.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        ProjectList.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        headerStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
        headerStyle.BackColor = Color.White;
        headerStyle.ForeColor = Color.FromArgb(96, 96, 96);
        headerStyle.Padding = new Padding(6, 0, 0, 0);
        headerStyle.SelectionBackColor = Color.White;
        headerStyle.SelectionForeColor = Color.FromArgb(96, 96, 96);
        ProjectList.ColumnHeadersDefaultCellStyle = headerStyle;
        ProjectList.ColumnHeadersHeight = 36;
        ProjectList.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        ProjectList.Columns.AddRange(new DataGridViewColumn[] { nameColumn, descriptionColumn, createdByColumn, createdAtColumn });
        cellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
        cellStyle.BackColor = Color.White;
        cellStyle.ForeColor = Color.FromArgb(27, 27, 27);
        cellStyle.Padding = new Padding(6, 0, 0, 0);
        cellStyle.SelectionBackColor = Color.FromArgb(225, 236, 248);
        cellStyle.SelectionForeColor = Color.FromArgb(27, 27, 27);
        ProjectList.DefaultCellStyle = cellStyle;
        ProjectList.Dock = DockStyle.Fill;
        ProjectList.EnableHeadersVisualStyles = false;
        ProjectList.GridColor = Color.FromArgb(235, 235, 235);
        ProjectList.MultiSelect = false;
        ProjectList.Location = new Point(32, 144);
        ProjectList.Name = "ProjectList";
        ProjectList.Size = new Size(796, 432);
        ProjectList.ReadOnly = true;
        ProjectList.RowHeadersVisible = false;
        ProjectList.RowTemplate.Height = 36;
        ProjectList.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        ProjectList.StandardTab = true;
        ProjectList.TabIndex = 3;
        //
        // nameColumn
        //
        nameColumn.DataPropertyName = "Name";
        nameStyle.Font = new Font("Yu Gothic UI", 9.75F, FontStyle.Bold);
        nameColumn.DefaultCellStyle = nameStyle;
        nameColumn.HeaderText = "プロジェクト名";
        nameColumn.MinimumWidth = 60;
        nameColumn.Name = "nameColumn";
        nameColumn.ReadOnly = true;
        nameColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
        nameColumn.Width = 240;
        //
        // descriptionColumn
        //
        descriptionColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        descriptionColumn.DataPropertyName = "DescriptionLine";
        descriptionColumn.HeaderText = "説明";
        descriptionColumn.MinimumWidth = 60;
        descriptionColumn.Name = "descriptionColumn";
        descriptionColumn.ReadOnly = true;
        descriptionColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
        //
        // createdByColumn
        //
        createdByColumn.DataPropertyName = "CreatedByName";
        createdByColumn.HeaderText = "作成者";
        createdByColumn.MinimumWidth = 60;
        createdByColumn.Name = "createdByColumn";
        createdByColumn.ReadOnly = true;
        createdByColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
        createdByColumn.Width = 130;
        //
        // createdAtColumn
        //
        createdAtColumn.DataPropertyName = "CreatedAtLabel";
        createdAtColumn.HeaderText = "作成日時";
        createdAtColumn.MinimumWidth = 60;
        createdAtColumn.Name = "createdAtColumn";
        createdAtColumn.ReadOnly = true;
        createdAtColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
        createdAtColumn.Width = 150;
        //
        // EmptyLabel
        //
        EmptyLabel.BackColor = Color.White;
        EmptyLabel.BorderStyle = BorderStyle.FixedSingle;
        EmptyLabel.Dock = DockStyle.Fill;
        EmptyLabel.ForeColor = Color.FromArgb(96, 96, 96);
        EmptyLabel.Location = new Point(32, 144);
        EmptyLabel.Name = "EmptyLabel";
        EmptyLabel.Size = new Size(796, 432);
        EmptyLabel.Text = "プロジェクトはまだありません。「＋  プロジェクトを作成」から作成できます。";
        EmptyLabel.TextAlign = ContentAlignment.MiddleCenter;
        EmptyLabel.Visible = false;
        //
        // errorSpacer
        //
        errorSpacer.Dock = DockStyle.Top;
        errorSpacer.Location = new Point(32, 132);
        errorSpacer.Name = "errorSpacer";
        errorSpacer.Size = new Size(796, 12);
        errorSpacer.TabIndex = 2;
        //
        // ErrorBar
        //
        ErrorBar.BackColor = Color.FromArgb(253, 231, 233);
        ErrorBar.Dock = DockStyle.Top;
        ErrorBar.ForeColor = Color.FromArgb(196, 43, 28);
        ErrorBar.Location = new Point(32, 96);
        ErrorBar.Name = "ErrorBar";
        ErrorBar.Padding = new Padding(10, 0, 10, 0);
        ErrorBar.Size = new Size(796, 36);
        ErrorBar.Text = "（エラーメッセージ）";
        ErrorBar.TextAlign = ContentAlignment.MiddleLeft;
        //
        // header
        //
        header.Controls.Add(titles);
        header.Controls.Add(actions);
        header.Dock = DockStyle.Top;
        header.Location = new Point(32, 24);
        header.Name = "header";
        header.Size = new Size(796, 72);
        header.TabIndex = 0;
        //
        // titles
        //
        titles.Controls.Add(titleLabel);
        titles.Controls.Add(subtitleLabel);
        titles.Dock = DockStyle.Fill;
        titles.FlowDirection = FlowDirection.TopDown;
        titles.Location = new Point(0, 0);
        titles.Name = "titles";
        titles.Size = new Size(456, 72);
        titles.TabIndex = 1;
        titles.WrapContents = false;
        //
        // titleLabel
        //
        titleLabel.AutoSize = true;
        titleLabel.Font = new Font("Yu Gothic UI", 18F, FontStyle.Bold);
        titleLabel.Margin = new Padding(0);
        titleLabel.Name = "titleLabel";
        titleLabel.Text = "プロジェクト";
        //
        // subtitleLabel
        //
        subtitleLabel.AutoSize = true;
        subtitleLabel.ForeColor = Color.FromArgb(96, 96, 96);
        subtitleLabel.Margin = new Padding(0, 4, 0, 0);
        subtitleLabel.Name = "subtitleLabel";
        subtitleLabel.Text = "プロジェクトの一覧です。";
        //
        // actions
        //
        actions.AutoSize = true;
        actions.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        actions.Controls.Add(RefreshButton);
        actions.Controls.Add(NewProjectButton);
        actions.Dock = DockStyle.Right;
        actions.Location = new Point(456, 0);
        actions.Name = "actions";
        actions.Size = new Size(340, 72);
        actions.TabIndex = 0;
        actions.WrapContents = false;
        //
        // RefreshButton
        //
        RefreshButton.AutoSize = true;
        RefreshButton.BackColor = Color.White;
        RefreshButton.Cursor = Cursors.Hand;
        RefreshButton.FlatAppearance.BorderColor = Color.FromArgb(220, 220, 220);
        RefreshButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(245, 245, 245);
        RefreshButton.FlatStyle = FlatStyle.Flat;
        RefreshButton.Margin = new Padding(8, 0, 0, 0);
        RefreshButton.MinimumSize = new Size(88, 34);
        RefreshButton.Name = "RefreshButton";
        RefreshButton.Padding = new Padding(10, 2, 10, 2);
        RefreshButton.TabIndex = 0;
        RefreshButton.Text = "⟳  更新";
        RefreshButton.UseVisualStyleBackColor = false;
        //
        // NewProjectButton
        //
        NewProjectButton.AutoSize = true;
        NewProjectButton.BackColor = Color.FromArgb(0, 103, 192);
        NewProjectButton.Cursor = Cursors.Hand;
        NewProjectButton.FlatAppearance.BorderColor = Color.FromArgb(0, 103, 192);
        NewProjectButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(0, 90, 168);
        NewProjectButton.FlatStyle = FlatStyle.Flat;
        NewProjectButton.ForeColor = Color.White;
        NewProjectButton.Margin = new Padding(8, 0, 0, 0);
        NewProjectButton.MinimumSize = new Size(88, 34);
        NewProjectButton.Name = "NewProjectButton";
        NewProjectButton.Padding = new Padding(10, 2, 10, 2);
        NewProjectButton.TabIndex = 1;
        NewProjectButton.Text = "＋  プロジェクトを作成";
        NewProjectButton.UseVisualStyleBackColor = false;
        //
        // ProjectsView
        //
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.FromArgb(243, 243, 243);
        Controls.Add(page);
        ForeColor = Color.FromArgb(27, 27, 27);
        Name = "ProjectsView";
        Size = new Size(860, 600);
        page.ResumeLayout(false);
        page.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)ProjectList).EndInit();
        header.ResumeLayout(false);
        header.PerformLayout();
        titles.ResumeLayout(false);
        titles.PerformLayout();
        actions.ResumeLayout(false);
        actions.PerformLayout();
        ResumeLayout(false);
    }

    #endregion

    private Panel page;
    private DataGridView ProjectList;
    private DataGridViewTextBoxColumn nameColumn;
    private DataGridViewTextBoxColumn descriptionColumn;
    private DataGridViewTextBoxColumn createdByColumn;
    private DataGridViewTextBoxColumn createdAtColumn;
    private Label EmptyLabel;
    private Panel errorSpacer;
    private Label ErrorBar;
    private Panel header;
    private FlowLayoutPanel titles;
    private Label titleLabel;
    private Label subtitleLabel;
    private FlowLayoutPanel actions;
    private Button RefreshButton;
    private Button NewProjectButton;
}
