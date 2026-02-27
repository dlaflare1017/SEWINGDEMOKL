using SewingProduction.Data;
using SewingProduction.Helpers;
using SewingProduction.Model;

namespace SewingProduction.Forms;

public class CustomerForm : BaseRoleForm
{
    private readonly AppDbContext _db = new(AppDbContext.DefaultConnectionString);
    private ListBox _listOrders = null!;
    private Panel _panelContent = null!;
    private Button _btnNewOrder = null!;
    private Button _btnConstructor = null!;

    public CustomerForm() : base("Экран заказчика")
    {
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        AddHeader("Экран заказчика");
        BackColor = AppColors.Accent2;

        _panelContent = new Panel { Dock = DockStyle.Fill, Padding = new Padding(12) };
        Controls.Add(_panelContent);

        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 4
        };
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        _panelContent.Controls.Add(root);

        var lblUser = new Label
        {
            Text = $"Пользователь: {LoginForm.CurrentUser?.Name ?? LoginForm.CurrentUser?.Login ?? ""}",
            AutoSize = true,
            Margin = new Padding(0, 0, 0, 8)
        };
        root.Controls.Add(lblUser, 0, 0);

        var toolbar = Ui.MakeToolbar();
        toolbar.Margin = new Padding(30, 30, 30, 30);

        _btnNewOrder = Ui.MakeButton("Новый заказ", BtnNewOrder_Click!, danger: true);
        _btnConstructor = Ui.MakeButton("Конструктор изделий", (_, _) => { using var f = new ProductConstructorForm(null); f.ShowDialog(); }, primary: true);
        toolbar.Controls.Add(_btnNewOrder);
        toolbar.Controls.Add(_btnConstructor);
        root.Controls.Add(toolbar, 0, 1);

        var lblOrders = new Label { Text = "Мои заказы:", AutoSize = true, Margin = new Padding(0, 0, 0, 6) };
        root.Controls.Add(lblOrders, 0, 2);

        _listOrders = new ListBox { Dock = DockStyle.Fill };
        _listOrders.DoubleClick += (_, _) => OpenOrderDetail();
        root.Controls.Add(_listOrders, 0, 3);

        LoadOrders();
    }

    private void LoadOrders()
    {
        var user = LoginForm.CurrentUser;
        if (user == null) return;
        var orders = _db.GetOrders(user.Login);
        _listOrders.Items.Clear();
        foreach (var o in orders)
            _listOrders.Items.Add($"№{o.Number} от {o.Date:dd.MM.yyyy} — {o.Stage}");
        if (_listOrders.Items.Count > 0)
            _listOrders.SelectedIndex = 0;
    }

    private void BtnNewOrder_Click(object? sender, EventArgs e)
    {
        using var f = new NewOrderForm(LoginForm.CurrentUser!.Login, _db);
        if (f.ShowDialog() == DialogResult.OK)
            LoadOrders();
    }

    private void OpenOrderDetail()
    {
        if (_listOrders.SelectedItem is not string s || !s.StartsWith("№")) return;
        var num = int.Parse(s.Split('№')[1].Split(' ')[0]);
        using var f = new OrderDetailForm(num, _db, readOnly: true);
        f.ShowDialog();
    }
}
