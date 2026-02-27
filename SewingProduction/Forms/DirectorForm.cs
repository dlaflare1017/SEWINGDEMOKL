using SewingProduction.Data;
using SewingProduction.Helpers;

namespace SewingProduction.Forms;

public class DirectorForm : BaseRoleForm
{
    private readonly AppDbContext _db = new(AppDbContext.DefaultConnectionString);
    private Button _btnProducts = null!;
    private Button _btnOrders = null!;
    private Button _btnReports = null!;
    private Panel _panelContent = null!;

    public DirectorForm() : base("Экран директора")
    {
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        AddHeader("Экран директора");
        BackColor = AppColors.Accent2;

        _panelContent = new Panel { Dock = DockStyle.Fill, Padding = new Padding(12) };
        Controls.Add(_panelContent);

        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2
        };
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        _panelContent.Controls.Add(root);

        var lblUser = new Label
        {
            Text = $"Руководитель: {LoginForm.CurrentUser?.Name ?? LoginForm.CurrentUser?.Login ?? ""}",
            AutoSize = true,
            Margin = new Padding(0, 0, 0, 8)
        };
        root.Controls.Add(lblUser, 0, 0);

        var toolbar = Ui.MakeToolbar();
        toolbar.Margin = new Padding(30, 30, 30, 30);

        _btnProducts = Ui.MakeButton("Список изделий", (_, _) => { using var f = new ProductsListForm(_db, canEdit: true); f.ShowDialog(); }, danger: true);
        _btnOrders = Ui.MakeButton("Заказы", (_, _) => { using var f = new OrdersListForm(_db); f.ShowDialog(); }, primary: true);
        _btnReports = Ui.MakeButton("Отчётность", (_, _) =>
        {
            var orders = _db.GetOrders();
            var msg = $"Всего заказов: {orders.Count}\nЗа последние 30 дней: {orders.Count(o => o.Date >= DateTime.Today.AddDays(-30))}";
            MessageBox.Show(msg, "Отчётность", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }, primary: true);

        toolbar.Controls.Add(_btnProducts);
        toolbar.Controls.Add(_btnOrders);
        toolbar.Controls.Add(_btnReports);
        root.Controls.Add(toolbar, 0, 1);
    }
}
