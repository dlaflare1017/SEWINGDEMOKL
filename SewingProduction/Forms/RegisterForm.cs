using SewingProduction.Data;
using SewingProduction.Helpers;

namespace SewingProduction.Forms;

public partial class RegisterForm : Form
{
    private readonly AppDbContext _db = new(AppDbContext.DefaultConnectionString);

    public RegisterForm()
    {
        InitializeComponent();
        ApplyStyle();
    }

    private void ApplyStyle()
    {
        BackColor = AppColors.Accent2;
        panelMain.BackColor = AppColors.Primary1;
        lblTitle.ForeColor = AppColors.TextOnLight;
        btnOk.BackColor = AppColors.Primary2;
        btnOk.ForeColor = AppColors.TextOnDark;
        btnCancel.BackColor = AppColors.Accent1;
    }

    private void btnOk_Click(object sender, EventArgs e)
    {
        var login = textLogin.Text.Trim();
        var password = textPassword.Text;
        var confirm = textConfirm.Text;
        var name = textName.Text.Trim();

        if (string.IsNullOrEmpty(login))
        {
            MessageBox.Show("Введите логин.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (password != confirm)
        {
            MessageBox.Show("Пароли не совпадают.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var (valid, msg) = PasswordValidator.Validate(password);
        if (!valid)
        {
            MessageBox.Show(msg, "Требования к паролю", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (_db.GetUserByLogin(login) != null)
        {
            MessageBox.Show("Пользователь с таким логином уже существует.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (_db.RegisterCustomer(login, password, string.IsNullOrWhiteSpace(name) ? null : name))
        {
            DialogResult = DialogResult.OK;
            Close();
        }
        else
            MessageBox.Show("Ошибка регистрации. Проверьте данные.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }

    private void btnCancel_Click(object sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
        Close();
    }
}
