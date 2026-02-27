using SewingProduction.Data;
using SewingProduction.Helpers;
using SewingProduction.Model;

namespace SewingProduction.Forms;

public partial class LoginForm : Form
{
    public static User? CurrentUser { get; set; }
    public static LoginForm? Instance { get; private set; }
    private readonly AppDbContext _db = new(AppDbContext.DefaultConnectionString);

    public LoginForm()
    {
        InitializeComponent();
        Instance = this;
        LoadLogo();
        ApplyStyle();
    }

    private void LoadLogo()
    {
        var path = Path.Combine(Application.StartupPath, "Resources", "logo.png");
        if (File.Exists(path))
            try { picLogo.Image = Image.FromFile(path); } catch { }
    }

    private void ApplyStyle()
    {
        BackColor = AppColors.Accent2;
        panelMain.BackColor = AppColors.Primary1;
        lblTitle.ForeColor = AppColors.TextOnLight;
        lblLogin.ForeColor = AppColors.TextOnLight;
        lblPassword.ForeColor = AppColors.TextOnLight;
        btnLogin.BackColor = AppColors.Primary2;
        btnLogin.ForeColor = AppColors.TextOnDark;
        btnRegister.BackColor = AppColors.Accent1;
        btnRegister.ForeColor = AppColors.TextOnLight;
    }

    private void btnLogin_Click(object sender, EventArgs e)
    {
        var login = textLogin.Text.Trim();
        var password = textPassword.Text;
        if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
        {
            MessageBox.Show("Введите логин и пароль.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var user = _db.GetUserByLogin(login);
        if (user == null || user.Password != password)
        {
            MessageBox.Show("Неверный логин или пароль.", "Ошибка входа", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        CurrentUser = user;
        Hide();
        Form next = user.Role switch
        {
            "Заказчик" => new CustomerForm(),
            "Менеджер" => new ManagerForm(),
            "Кладовщик" => new WarehouseForm(),
            "Руководитель" => new DirectorForm(),
            _ => new CustomerForm()
        };
        next.FormClosed += (_, _) => { Instance?.Show(); };
        next.Show();
    }

    private void btnRegister_Click(object sender, EventArgs e)
    {
        using var reg = new RegisterForm();
        if (reg.ShowDialog() == DialogResult.OK)
            MessageBox.Show("Регистрация успешна. Войдите, используя логин и пароль.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        if (e.CloseReason == CloseReason.UserClosing && CurrentUser != null)
        {
            CurrentUser = null;
        }
        base.OnFormClosing(e);
    }
}
