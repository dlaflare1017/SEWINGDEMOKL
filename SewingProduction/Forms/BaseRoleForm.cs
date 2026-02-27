using SewingProduction.Helpers;

namespace SewingProduction.Forms;

public abstract class BaseRoleForm : Form
{
    protected Panel PanelHeader = null!;
    protected PictureBox PicLogo = null!;
    protected Label LblTitle = null!;
    protected Button BtnLogout = null!;

    protected BaseRoleForm(string title)
    {
        Ui.ApplyDefaults(this, title, new Size(1100, 700), new Size(900, 600));
        StartPosition = FormStartPosition.CenterScreen;
        Load += (_, _) => LoadLogo();
    }

    protected void LoadLogo()
    {
        var path = Path.Combine(Application.StartupPath, "Resources", "logo.png");
        if (File.Exists(path) && PicLogo != null)
            try { PicLogo.Image = Image.FromFile(path); } catch { }
    }

    protected void AddHeader(string titleText)
    {
        PanelHeader = new Panel
        {
            Dock = DockStyle.Top,
            Height = 78,
            BackColor = AppColors.Accent1,
            Padding = new Padding(12)
        };

        PicLogo = new PictureBox
        {
            Size = new Size(50, 50),
            Location = new Point(12, 10),
            SizeMode = PictureBoxSizeMode.Zoom
        };

        LblTitle = new Label
        {
            Text = titleText,
            Font = new Font(Font.FontFamily, 18F, FontStyle.Bold),
            ForeColor = AppColors.TextOnLight,
            AutoSize = true,
            Location = new Point(72, 22)
        };

        BtnLogout = new Button
        {
            Text = "Выход",
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Padding = new Padding(14, 6, 14, 6),
            Anchor = AnchorStyles.Top | AnchorStyles.Right,
            BackColor = AppColors.Primary2,
            ForeColor = AppColors.TextOnDark,
            FlatStyle = FlatStyle.Flat
        };
        BtnLogout.FlatAppearance.BorderSize = 0;

        BtnLogout.Click += (_, _) =>
        {
            LoginForm.CurrentUser = null;
            Close();
            LoginForm.Instance?.Show();
        };

        PanelHeader.Resize += (_, _) =>
        {
            BtnLogout.Location = new Point(PanelHeader.Width - BtnLogout.Width - 16, (PanelHeader.Height - BtnLogout.Height) / 2);
        };

        PanelHeader.Controls.Add(PicLogo);
        PanelHeader.Controls.Add(LblTitle);
        PanelHeader.Controls.Add(BtnLogout);
        Controls.Add(PanelHeader);
    }
}
