namespace SewingProduction.Forms;

partial class LoginForm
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
        panelHeader = new Panel();
        picLogo = new PictureBox();
        lblTitle = new Label();
        panelMain = new Panel();
        lblPassword = new Label();
        textPassword = new TextBox();
        lblLogin = new Label();
        textLogin = new TextBox();
        btnLogin = new Button();
        btnRegister = new Button();
        panelHeader.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
        panelMain.SuspendLayout();
        SuspendLayout();
        // 
        // panelHeader
        // 
        panelHeader.BackColor = Color.FromArgb(209, 238, 252);
        panelHeader.Controls.Add(picLogo);
        panelHeader.Controls.Add(lblTitle);
        panelHeader.Dock = DockStyle.Top;
        panelHeader.Location = new Point(0, 0);
        panelHeader.Name = "panelHeader";
        panelHeader.Size = new Size(560, 92);
        panelHeader.TabIndex = 0;
        // 
        // picLogo
        // 
        picLogo.Location = new Point(12, 10);
        picLogo.Name = "picLogo";
        picLogo.Size = new Size(60, 60);
        picLogo.SizeMode = PictureBoxSizeMode.Zoom;
        picLogo.TabIndex = 0;
        picLogo.TabStop = false;
        // 
        // lblTitle
        // 
        lblTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        lblTitle.Location = new Point(84, 18);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(464, 56);
        lblTitle.TabIndex = 1;
        lblTitle.Text = "Швейное производство — Вход";
        lblTitle.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // panelMain
        // 
        panelMain.Controls.Add(lblPassword);
        panelMain.Controls.Add(textPassword);
        panelMain.Controls.Add(lblLogin);
        panelMain.Controls.Add(textLogin);
        panelMain.Controls.Add(btnLogin);
        panelMain.Controls.Add(btnRegister);
        panelMain.Dock = DockStyle.Fill;
        panelMain.Location = new Point(0, 92);
        panelMain.Name = "panelMain";
        panelMain.Padding = new Padding(12);
        panelMain.Size = new Size(560, 288);
        panelMain.TabIndex = 1;
        // 
        // lblLogin
        // 
        lblLogin.AutoSize = true;
        lblLogin.Location = new Point(15, 20);
        lblLogin.Name = "lblLogin";
        lblLogin.Size = new Size(44, 15);
        lblLogin.TabIndex = 0;
        lblLogin.Text = "Логин:";
        // 
        // textLogin
        // 
        textLogin.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        textLogin.Location = new Point(15, 44);
        textLogin.Name = "textLogin";
        textLogin.Size = new Size(530, 29);
        textLogin.TabIndex = 1;
        // 
        // lblPassword
        // 
        lblPassword.AutoSize = true;
        lblPassword.Location = new Point(15, 75);
        lblPassword.Name = "lblPassword";
        lblPassword.Size = new Size(51, 15);
        lblPassword.TabIndex = 2;
        lblPassword.Text = "Пароль:";
        // 
        // textPassword
        // 
        textPassword.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        textPassword.Location = new Point(15, 106);
        textPassword.Name = "textPassword";
        textPassword.PasswordChar = '*';
        textPassword.Size = new Size(530, 29);
        textPassword.TabIndex = 3;
        // 
        // btnLogin
        // 
        btnLogin.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        btnLogin.Location = new Point(15, 158);
        btnLogin.Name = "btnLogin";
        btnLogin.Size = new Size(180, 44);
        btnLogin.TabIndex = 4;
        btnLogin.Text = "Вход";
        btnLogin.UseVisualStyleBackColor = false;
        btnLogin.Click += btnLogin_Click;
        // 
        // btnRegister
        // 
        btnRegister.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnRegister.Location = new Point(210, 158);
        btnRegister.Name = "btnRegister";
        btnRegister.Size = new Size(335, 44);
        btnRegister.TabIndex = 5;
        btnRegister.Text = "Регистрация заказчика";
        btnRegister.UseVisualStyleBackColor = false;
        btnRegister.Click += btnRegister_Click;
        // 
        // LoginForm
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(560, 380);
        Controls.Add(panelMain);
        Controls.Add(panelHeader);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        MinimumSize = new Size(560, 380);
        Name = "LoginForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Авторизация";
        panelHeader.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
        panelMain.ResumeLayout(false);
        panelMain.PerformLayout();
        ResumeLayout(false);
    }

    #endregion

    private Panel panelHeader;
    private PictureBox picLogo;
    private Label lblTitle;
    private Panel panelMain;
    private Label lblLogin;
    private TextBox textLogin;
    private Label lblPassword;
    private TextBox textPassword;
    private Button btnLogin;
    private Button btnRegister;
}
