using SewingProduction.Data;
using SewingProduction.Helpers;
using SewingProduction.Model;

namespace SewingProduction.Forms;

public class ManagerForm : BaseRoleForm
{
    private readonly AppDbContext _db = new(AppDbContext.DefaultConnectionString);
    private DataGridView _gridProducts = null!;
    private Button _btnProducts = null!;
    private Button _btnOrders = null!;
    private Button _btnConstructor = null!;
    private Panel _panelContent = null!;

    public ManagerForm() : base("Экран менеджера")
    {
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        AddHeader("Экран менеджера");
        BackColor = AppColors.Accent2;

        _panelContent = new Panel { Dock = DockStyle.Fill, Padding = new Padding(12) };
        Controls.Add(_panelContent);

        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 4,
            Padding = new Padding(0)
        };
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize)); // user
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize)); // toolbar
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize)); // caption
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100)); // grid
        _panelContent.Controls.Add(root);

        var lblUser = new Label
        {
            Text = $"Менеджер: {LoginForm.CurrentUser?.Name ?? LoginForm.CurrentUser?.Login ?? ""}",
            AutoSize = true,
            Margin = new Padding(0, 0, 0, 8)
        };
        root.Controls.Add(lblUser, 0, 0);

        var toolbar = Ui.MakeToolbar();
        toolbar.Margin = new Padding(30, 30, 30, 30);

        _btnProducts = Ui.MakeButton("Список изделий", (_, _) => OpenProductsForm(), danger: true);
        _btnOrders = Ui.MakeButton("Заказы", (_, _) => OpenOrdersForm(), primary: true);
        _btnConstructor = Ui.MakeButton("Конструктор изделий", (_, _) => { using var f = new ProductConstructorForm(null); f.ShowDialog(); }, primary: true);
        toolbar.Controls.Add(_btnProducts);
        toolbar.Controls.Add(_btnOrders);
        toolbar.Controls.Add(_btnConstructor);
        root.Controls.Add(toolbar, 0, 1);

        var lblList = new Label { Text = "Изделия:", AutoSize = true, Margin = new Padding(0, 0, 0, 6) };
        root.Controls.Add(lblList, 0, 2);

        _gridProducts = new DataGridView();
        Ui.StyleGrid(_gridProducts);
        root.Controls.Add(_gridProducts, 0, 3);

        LoadProducts();
    }

    private void LoadProducts()
    {
        var list = _db.GetProducts();
        _gridProducts.DataSource = null;
        _gridProducts.Columns.Clear();
        _gridProducts.DataSource = list;
    }

    private void OpenProductsForm()
    {
        using var f = new ProductsListForm(_db, canEdit: true);
        f.ShowDialog();
        LoadProducts();
    }

    private void OpenOrdersForm()
    {
        using var f = new OrdersListForm(_db);
        f.ShowDialog();
    }
}
