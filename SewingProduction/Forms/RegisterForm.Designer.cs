namespace SewingProduction.Forms;

partial class RegisterForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
            components.Dispose();
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        lblTitle = new Label();
        panelMain = new Panel();
        textName = new TextBox();
        lblName = new Label();
        textConfirm = new TextBox();
        lblConfirm = new Label();
        textPassword = new TextBox();
        lblPassword = new Label();
        textLogin = new TextBox();
        lblLogin = new Label();
        lblHint = new Label();
        btnOk = new Button();
        btnCancel = new Button();
        panelMain.SuspendLayout();
        SuspendLayout();
        // 
        // lblTitle
        // 
        lblTitle.Dock = DockStyle.Top;
        lblTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        lblTitle.Location = new Point(0, 0);
        lblTitle.Margin = new Padding(4, 0, 4, 0);
        lblTitle.Name = "lblTitle";
        lblTitle.Padding = new Padding(17, 13, 11, 13);
        lblTitle.Size = new Size(549, 73);
        lblTitle.TabIndex = 0;
        lblTitle.Text = "Регистрация заказчика";
        // 
        // panelMain
        // 
        panelMain.Controls.Add(textName);
        panelMain.Controls.Add(lblName);
        panelMain.Controls.Add(textConfirm);
        panelMain.Controls.Add(lblConfirm);
        panelMain.Controls.Add(textPassword);
        panelMain.Controls.Add(lblPassword);
        panelMain.Controls.Add(textLogin);
        panelMain.Controls.Add(lblLogin);
        panelMain.Controls.Add(lblHint);
        panelMain.Controls.Add(btnOk);
        panelMain.Controls.Add(btnCancel);
        panelMain.Dock = DockStyle.Fill;
        panelMain.Location = new Point(0, 73);
        panelMain.Margin = new Padding(4, 5, 4, 5);
        panelMain.Name = "panelMain";
        panelMain.Padding = new Padding(17, 20, 17, 20);
        panelMain.Size = new Size(549, 481);
        panelMain.TabIndex = 1;
        // 
        // textName
        // 
        textName.Location = new Point(21, 313);
        textName.Margin = new Padding(4, 5, 4, 5);
        textName.Name = "textName";
        textName.Size = new Size(498, 31);
        textName.TabIndex = 7;
        // 
        // lblName
        // 
        lblName.AutoSize = true;
        lblName.Location = new Point(21, 283);
        lblName.Margin = new Padding(4, 0, 4, 0);
        lblName.Name = "lblName";
        lblName.Size = new Size(139, 25);
        lblName.TabIndex = 6;
        lblName.Text = "Наименование:";
        // 
        // textConfirm
        // 
        textConfirm.Location = new Point(21, 230);
        textConfirm.Margin = new Padding(4, 5, 4, 5);
        textConfirm.Name = "textConfirm";
        textConfirm.PasswordChar = '*';
        textConfirm.Size = new Size(498, 31);
        textConfirm.TabIndex = 5;
        // 
        // lblConfirm
        // 
        lblConfirm.AutoSize = true;
        lblConfirm.Location = new Point(21, 200);
        lblConfirm.Margin = new Padding(4, 0, 4, 0);
        lblConfirm.Name = "lblConfirm";
        lblConfirm.Size = new Size(148, 25);
        lblConfirm.TabIndex = 4;
        lblConfirm.Text = "Подтверждение:";
        // 
        // textPassword
        // 
        textPassword.Location = new Point(21, 147);
        textPassword.Margin = new Padding(4, 5, 4, 5);
        textPassword.Name = "textPassword";
        textPassword.PasswordChar = '*';
        textPassword.Size = new Size(498, 31);
        textPassword.TabIndex = 3;
        // 
        // lblPassword
        // 
        lblPassword.AutoSize = true;
        lblPassword.Location = new Point(21, 117);
        lblPassword.Margin = new Padding(4, 0, 4, 0);
        lblPassword.Name = "lblPassword";
        lblPassword.Size = new Size(78, 25);
        lblPassword.TabIndex = 2;
        lblPassword.Text = "Пароль:";
        // 
        // textLogin
        // 
        textLogin.Location = new Point(21, 63);
        textLogin.Margin = new Padding(4, 5, 4, 5);
        textLogin.Name = "textLogin";
        textLogin.Size = new Size(498, 31);
        textLogin.TabIndex = 1;
        // 
        // lblLogin
        // 
        lblLogin.AutoSize = true;
        lblLogin.Location = new Point(21, 33);
        lblLogin.Margin = new Padding(4, 0, 4, 0);
        lblLogin.Name = "lblLogin";
        lblLogin.Size = new Size(66, 25);
        lblLogin.TabIndex = 0;
        lblLogin.Text = "Логин:";
        // 
        // lblHint
        // 
        lblHint.AutoSize = true;
        lblHint.Font = new Font("Segoe UI", 8F);
        lblHint.ForeColor = Color.Gray;
        lblHint.Location = new Point(21, 363);
        lblHint.Margin = new Padding(4, 0, 4, 0);
        lblHint.Name = "lblHint";
        lblHint.Size = new Size(510, 21);
        lblHint.TabIndex = 8;
        lblHint.Text = "Пароль: мин. 6 символов, 1 прописная, 1 цифра, 1 символ из !@#$%^";
        lblHint.UseMnemonic = false;
        // 
        // btnOk
        // 
        btnOk.Location = new Point(21, 417);
        btnOk.Margin = new Padding(4, 5, 4, 5);
        btnOk.Name = "btnOk";
        btnOk.Size = new Size(243, 47);
        btnOk.TabIndex = 9;
        btnOk.Text = "Зарегистрировать";
        btnOk.UseVisualStyleBackColor = false;
        btnOk.Click += btnOk_Click;
        // 
        // btnCancel
        // 
        btnCancel.Location = new Point(279, 417);
        btnCancel.Margin = new Padding(4, 5, 4, 5);
        btnCancel.Name = "btnCancel";
        btnCancel.Size = new Size(243, 47);
        btnCancel.TabIndex = 10;
        btnCancel.Text = "Отмена";
        btnCancel.UseVisualStyleBackColor = false;
        btnCancel.Click += btnCancel_Click;
        // 
        // RegisterForm
        // 
        AutoScaleDimensions = new SizeF(10F, 25F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(549, 554);
        Controls.Add(panelMain);
        Controls.Add(lblTitle);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        Margin = new Padding(4, 5, 4, 5);
        MaximizeBox = false;
        Name = "RegisterForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Регистрация";
        panelMain.ResumeLayout(false);
        panelMain.PerformLayout();
        ResumeLayout(false);
    }

    #endregion

    private Label lblTitle;
    private Panel panelMain;
    private TextBox textLogin;
    private Label lblLogin;
    private TextBox textPassword;
    private Label lblPassword;
    private TextBox textConfirm;
    private Label lblConfirm;
    private TextBox textName;
    private Label lblName;
    private Label lblHint;
    private Button btnOk;
    private Button btnCancel;
}
