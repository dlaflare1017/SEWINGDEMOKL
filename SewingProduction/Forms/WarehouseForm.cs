using SewingProduction.Data;
using SewingProduction.Helpers;

namespace SewingProduction.Forms;

public class WarehouseForm : BaseRoleForm
{
    private readonly AppDbContext _db = new(AppDbContext.DefaultConnectionString);
    private Button _btnFabrics = null!;
    private Button _btnAccessories = null!;
    private Panel _panelContent = null!;

    public WarehouseForm() : base("Экран кладовщика")
    {
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        AddHeader("Экран кладовщика");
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
            Text = $"Кладовщик: {LoginForm.CurrentUser?.Name ?? LoginForm.CurrentUser?.Login ?? ""}",
            AutoSize = true,
            Margin = new Padding(0, 0, 0, 8)
        };
        root.Controls.Add(lblUser, 0, 0);

        var toolbar = Ui.MakeToolbar();
        toolbar.Margin = new Padding(30, 30, 30, 30);

        _btnFabrics = Ui.MakeButton("Список тканей", (_, _) => { using var f = new FabricsListForm(_db); f.ShowDialog(); }, danger: true);
        _btnAccessories = Ui.MakeButton("Список фурнитуры", (_, _) => { using var f = new AccessoriesListForm(_db); f.ShowDialog(); }, primary: true);
        toolbar.Controls.Add(_btnFabrics);
        toolbar.Controls.Add(_btnAccessories);
        root.Controls.Add(toolbar, 0, 1);
    }
}
