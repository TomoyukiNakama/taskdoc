namespace TaskDoc.WinFormsApp;

/// <summary>
/// Colors and small styling behaviors used from code. The static look of each view (colors, fonts, sizes) lives in
/// its .Designer.cs so it can be edited in the Visual Studio designer; keep the colors there in step with these.
/// Light theme only: .NET 8 Windows Forms has no dark mode.
/// </summary>
public static class Ui
{
    public static readonly Color Surface = Color.White;

    /// <summary>Background of the selected sidebar item.</summary>
    public static readonly Color Selected = Color.FromArgb(225, 236, 248);

    /// <summary>Circle and letter colors of user icons: dark circles with a white letter, pale ones with a dark letter.</summary>
    private static readonly (Color Circle, Color Letter)[] UserIconPalette =
    [
        (Color.FromArgb(0, 95, 184), Color.White),
        (Color.FromArgb(16, 124, 16), Color.White),
        (Color.FromArgb(196, 43, 28), Color.White),
        (Color.FromArgb(135, 100, 184), Color.White),
        (Color.FromArgb(0, 120, 130), Color.White),
        (Color.FromArgb(194, 57, 179), Color.White),
        (Color.FromArgb(202, 80, 16), Color.White),
        (Color.FromArgb(72, 84, 96), Color.White),
        (Color.FromArgb(255, 228, 150), Color.FromArgb(110, 75, 0)),
        (Color.FromArgb(198, 235, 200), Color.FromArgb(14, 90, 14)),
        (Color.FromArgb(200, 225, 250), Color.FromArgb(0, 70, 140)),
        (Color.FromArgb(250, 210, 215), Color.FromArgb(150, 30, 40)),
    ];

    /// <summary>
    /// The colors of a user's icon, chosen from the name: the same name always gets the same colors (on every
    /// machine and every run, so string.GetHashCode, which differs per process, is not used).
    /// </summary>
    public static (Color Circle, Color Letter) UserIconColors(string name)
    {
        // FNV-1a over the UTF-16 code units.
        var hash = 2166136261;
        foreach (var c in name)
        {
            hash = (hash ^ c) * 16777619;
        }

        return UserIconPalette[hash % (uint)UserIconPalette.Length];
    }

    private static readonly Color DisabledFill = Color.FromArgb(230, 230, 230);

    /// <summary>
    /// Flat buttons keep their colors when disabled; fade them so the state is visible. Call after
    /// InitializeComponent: the colors set in the designer are the enabled look.
    /// </summary>
    public static void FadeWhenDisabled(params Button[] buttons)
    {
        foreach (var button in buttons)
        {
            var back = button.BackColor;
            var border = button.FlatAppearance.BorderColor;
            void Apply()
            {
                button.BackColor = button.Enabled ? back : DisabledFill;
                button.FlatAppearance.BorderColor = button.Enabled ? border : DisabledFill;
            }

            button.EnabledChanged += (_, _) => Apply();
            Apply();
        }
    }
}
