using System.Drawing;

namespace SewingProduction.Helpers;

public static class Ui
{
    // Slightly larger base font for readability and to reduce clipping on common DPI settings.
    public static readonly Font DefaultFont = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);

    public static void ApplyDefaults(Form f, string title, Size size, Size min)
    {
        f.Text = title;
        f.StartPosition = FormStartPosition.CenterParent;
        f.AutoScaleMode = AutoScaleMode.Font;
        f.Font = DefaultFont;
        f.BackColor = AppColors.Accent2;
        f.Size = size;
        f.MinimumSize = min;
    }

    public static Button MakeButton(string text, EventHandler onClick, bool primary = false, bool danger = false)
    {
        var b = new Button
        {
            Text = text,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Padding = new Padding(18, 8, 18, 8),
            Margin = new Padding(0, 0, 8, 0),
            FlatStyle = FlatStyle.Flat
        };
        b.FlatAppearance.BorderSize = 0;
        if (danger)
        {
            b.BackColor = AppColors.Primary2;
            b.ForeColor = AppColors.TextOnDark;
        }
        else if (primary)
        {
            b.BackColor = AppColors.Primary1;
            b.ForeColor = AppColors.TextOnLight;
        }
        else
        {
            b.BackColor = Color.White;
            b.ForeColor = AppColors.TextOnLight;
            b.FlatAppearance.BorderSize = 1;
            b.FlatAppearance.BorderColor = Color.FromArgb(210, 210, 210);
        }

        b.Click += onClick;
        return b;
    }

    public static FlowLayoutPanel MakeToolbar()
        => new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 64,
            Padding = new Padding(12, 10, 12, 10),
            WrapContents = false,
            AutoScroll = true,
            BackColor = AppColors.Accent2
        };

    public static void StyleGrid(DataGridView grid)
    {
        grid.Dock = DockStyle.Fill;
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.ReadOnly = true;
        grid.MultiSelect = false;
        grid.RowHeadersVisible = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.BackgroundColor = Color.White;
        grid.BorderStyle = BorderStyle.FixedSingle;
        grid.ColumnHeadersHeight = 34;
        grid.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle { BackColor = AppColors.Accent2 };
        grid.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle { BackColor = AppColors.Primary1 };
    }
}
