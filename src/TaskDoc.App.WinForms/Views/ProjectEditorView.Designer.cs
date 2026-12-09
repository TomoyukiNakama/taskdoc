#nullable disable

namespace TaskDoc.WinFormsApp.Views;

partial class ProjectEditorView
{
    #region Windows Form Designer generated code

    /// <summary>
    /// Required method for Designer support - do not modify
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        formLayout = new TableLayoutPanel();
        TitleLabel = new Label();
        nameLabel = new Label();
        NameBox = new TextBox();
        descriptionLabel = new Label();
        DescriptionBox = new TextBox();
        ErrorBar = new Label();
        buttonsRow = new FlowLayoutPanel();
        CancelButton = new Button();
        SaveButton = new Button();
        formLayout.SuspendLayout();
        buttonsRow.SuspendLayout();
        SuspendLayout();
        //
        // formLayout
        //
        formLayout.AutoSize = true;
        formLayout.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        formLayout.ColumnCount = 1;
        formLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 440F));
        formLayout.Controls.Add(TitleLabel, 0, 0);
        formLayout.Controls.Add(nameLabel, 0, 1);
        formLayout.Controls.Add(NameBox, 0, 2);
        formLayout.Controls.Add(descriptionLabel, 0, 3);
        formLayout.Controls.Add(DescriptionBox, 0, 4);
        formLayout.Controls.Add(ErrorBar, 0, 5);
        formLayout.Controls.Add(buttonsRow, 0, 6);
        formLayout.Location = new Point(24, 20);
        formLayout.Name = "formLayout";
        formLayout.RowCount = 7;
        formLayout.RowStyles.Add(new RowStyle());
        formLayout.RowStyles.Add(new RowStyle());
        formLayout.RowStyles.Add(new RowStyle());
        formLayout.RowStyles.Add(new RowStyle());
        formLayout.RowStyles.Add(new RowStyle());
        formLayout.RowStyles.Add(new RowStyle());
        formLayout.RowStyles.Add(new RowStyle());
        formLayout.TabIndex = 0;
        //
        // TitleLabel
        //
        TitleLabel.AutoSize = true;
        TitleLabel.Font = new Font("Yu Gothic UI", 14F, FontStyle.Bold);
        TitleLabel.Margin = new Padding(0);
        TitleLabel.Name = "TitleLabel";
        TitleLabel.Text = "プロジェクトを作成";
        //
        // nameLabel
        //
        nameLabel.AutoSize = true;
        nameLabel.Font = new Font("Yu Gothic UI", 9.75F, FontStyle.Bold);
        nameLabel.Margin = new Padding(0, 12, 0, 4);
        nameLabel.Name = "nameLabel";
        nameLabel.Text = "プロジェクト名";
        //
        // NameBox
        //
        NameBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        NameBox.BorderStyle = BorderStyle.FixedSingle;
        NameBox.Font = new Font("Yu Gothic UI", 10.75F);
        NameBox.Margin = new Padding(0);
        NameBox.MaxLength = 100;
        NameBox.Name = "NameBox";
        NameBox.TabIndex = 0;
        //
        // descriptionLabel
        //
        descriptionLabel.AutoSize = true;
        descriptionLabel.Font = new Font("Yu Gothic UI", 9.75F, FontStyle.Bold);
        descriptionLabel.Margin = new Padding(0, 12, 0, 4);
        descriptionLabel.Name = "descriptionLabel";
        descriptionLabel.Text = "説明（任意）";
        //
        // DescriptionBox
        //
        DescriptionBox.AcceptsReturn = true;
        DescriptionBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        DescriptionBox.BorderStyle = BorderStyle.FixedSingle;
        DescriptionBox.Font = new Font("Yu Gothic UI", 10.75F);
        DescriptionBox.Margin = new Padding(0);
        DescriptionBox.MaxLength = 2000;
        DescriptionBox.Multiline = true;
        DescriptionBox.Name = "DescriptionBox";
        DescriptionBox.ScrollBars = ScrollBars.Vertical;
        DescriptionBox.Size = new Size(440, 110);
        DescriptionBox.TabIndex = 1;
        //
        // ErrorBar
        //
        ErrorBar.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        ErrorBar.AutoSize = true;
        ErrorBar.BackColor = Color.FromArgb(253, 231, 233);
        ErrorBar.ForeColor = Color.FromArgb(196, 43, 28);
        ErrorBar.Margin = new Padding(0, 12, 0, 0);
        ErrorBar.MaximumSize = new Size(440, 0);
        ErrorBar.Name = "ErrorBar";
        ErrorBar.Padding = new Padding(10, 8, 10, 8);
        ErrorBar.Text = "（エラーメッセージ）";
        //
        // buttonsRow
        //
        buttonsRow.Anchor = AnchorStyles.Right;
        buttonsRow.AutoSize = true;
        buttonsRow.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        buttonsRow.Controls.Add(CancelButton);
        buttonsRow.Controls.Add(SaveButton);
        buttonsRow.Margin = new Padding(0, 16, 0, 0);
        buttonsRow.Name = "buttonsRow";
        buttonsRow.TabIndex = 2;
        buttonsRow.WrapContents = false;
        //
        // CancelButton
        //
        CancelButton.AutoSize = true;
        CancelButton.BackColor = Color.White;
        CancelButton.Cursor = Cursors.Hand;
        CancelButton.FlatAppearance.BorderColor = Color.FromArgb(220, 220, 220);
        CancelButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(245, 245, 245);
        CancelButton.FlatStyle = FlatStyle.Flat;
        CancelButton.Margin = new Padding(8, 0, 0, 0);
        CancelButton.MinimumSize = new Size(88, 34);
        CancelButton.Name = "CancelButton";
        CancelButton.Padding = new Padding(10, 2, 10, 2);
        CancelButton.TabIndex = 0;
        CancelButton.Text = "キャンセル";
        CancelButton.UseVisualStyleBackColor = false;
        //
        // SaveButton
        //
        SaveButton.AutoSize = true;
        SaveButton.BackColor = Color.FromArgb(0, 103, 192);
        SaveButton.Cursor = Cursors.Hand;
        SaveButton.FlatAppearance.BorderColor = Color.FromArgb(0, 103, 192);
        SaveButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(0, 90, 168);
        SaveButton.FlatStyle = FlatStyle.Flat;
        SaveButton.ForeColor = Color.White;
        SaveButton.Margin = new Padding(8, 0, 0, 0);
        SaveButton.MinimumSize = new Size(88, 34);
        SaveButton.Name = "SaveButton";
        SaveButton.Padding = new Padding(10, 2, 10, 2);
        SaveButton.TabIndex = 1;
        SaveButton.Text = "作成";
        SaveButton.UseVisualStyleBackColor = false;
        //
        // ProjectEditorView
        //
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        AutoSize = true;
        AutoSizeMode = AutoSizeMode.GrowAndShrink;
        BackColor = Color.White;
        Controls.Add(formLayout);
        ForeColor = Color.FromArgb(27, 27, 27);
        Name = "ProjectEditorView";
        Padding = new Padding(24, 20, 24, 20);
        formLayout.ResumeLayout(false);
        formLayout.PerformLayout();
        buttonsRow.ResumeLayout(false);
        buttonsRow.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private TableLayoutPanel formLayout;
    private Label TitleLabel;
    private Label nameLabel;
    private TextBox NameBox;
    private Label descriptionLabel;
    private TextBox DescriptionBox;
    private Label ErrorBar;
    private FlowLayoutPanel buttonsRow;
    private Button CancelButton;
    private Button SaveButton;
}
