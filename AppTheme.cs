namespace WvWSummaryTool;

internal static class AppTheme
{
    public static readonly Color Background = Color.FromArgb(20, 23, 29);
    public static readonly Color Surface = Color.FromArgb(30, 35, 43);
    public static readonly Color Text = Color.FromArgb(233, 235, 239);
    public static readonly Color Muted = Color.FromArgb(162, 173, 189);
    public static readonly Color Gold = Color.FromArgb(215, 181, 112);
    public static Color Team(string color) => color switch
    {
        "Red" => Color.FromArgb(239, 119, 124),
        "Green" => Color.FromArgb(113, 204, 157),
        _ => Color.FromArgb(117, 173, 245)
    };

    public static void Apply(Control control)
    {
        control.BackColor = control is Form ? Background : Surface;
        control.ForeColor = Text;
        if (control is Form form) form.Font = new Font("Segoe UI", 10);
        if (control is Button button)
        {
            button.UseVisualStyleBackColor = false;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderColor = Color.FromArgb(65, 75, 90);
            button.FlatAppearance.MouseOverBackColor = Color.FromArgb(48, 57, 70);
            button.FlatAppearance.MouseDownBackColor = Color.FromArgb(62, 72, 85);
            button.Padding = new Padding(10, 5, 10, 5);
            button.Cursor = Cursors.Hand;
            button.MinimumSize = new Size(0, 36);
        }
        if (control is Label) control.BackColor = Color.Transparent;
        if (control is TextBox box) box.BorderStyle = BorderStyle.FixedSingle;
        if (control is ListBox list)
        {
            list.BorderStyle = BorderStyle.None;
            list.IntegralHeight = false;
            list.ItemHeight = 32;
        }
        foreach (Control child in control.Controls) Apply(child);
    }

    public static void Primary(Button button)
    {
        button.BackColor = Gold;
        button.ForeColor = Background;
        button.Font = new Font("Segoe UI", 11, FontStyle.Bold);
        button.FlatAppearance.BorderColor = Gold;
        button.FlatAppearance.MouseOverBackColor = Color.FromArgb(235, 204, 145);
        button.FlatAppearance.MouseDownBackColor = Color.FromArgb(190, 155, 90);
    }
}
