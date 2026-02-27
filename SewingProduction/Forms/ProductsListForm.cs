using SewingProduction.Data;
using SewingProduction.Helpers;
using SewingProduction.Model;

namespace SewingProduction.Forms;

public class ProductsListForm : Form
{
    private readonly AppDbContext _db;
    private readonly bool _canEdit;
    private DataGridView _grid = null!;

    public ProductsListForm(AppDbContext db, bool canEdit)
    {
        _db = db;
        _canEdit = canEdit;
        Ui.ApplyDefaults(this, "Список изделий", new Size(1000, 680), new Size(820, 540));
        InitializeComponent();
        LoadData();
    }

    private void InitializeComponent()
    {
        var toolbar = Ui.MakeToolbar();

        if (_canEdit)
        {
            toolbar.Controls.Add(Ui.MakeButton("Добавить", (_, _) => AddProduct(), primary: true));
            toolbar.Controls.Add(Ui.MakeButton("Изменить", (_, _) => EditProduct(), primary: true));
            toolbar.Controls.Add(Ui.MakeButton("Удалить", (_, _) => DeleteProduct(), danger: true));
            toolbar.Controls.Add(Ui.MakeButton("Конструктор", (_, _) => OpenConstructor(), primary: false));
        }
        else
        {
            toolbar.Controls.Add(new Label { Text = "Только просмотр", AutoSize = true, Padding = new Padding(0, 8, 0, 0) });
        }

        Controls.Add(toolbar);

        _grid = new DataGridView();
        Ui.StyleGrid(_grid);
        Controls.Add(_grid);

        _grid.DoubleClick += (_, _) => { if (_canEdit) EditProduct(); };
        Shown += (_, _) => _grid.ClearSelection();
    }

    private void LoadData() => _grid.DataSource = _db.GetProducts();

    private Product? GetSelected() => _grid.CurrentRow?.DataBoundItem as Product;

    private void AddProduct()
    {
        var p = new Product();
        using var edit = new ProductEditForm(p, _db);
        if (edit.ShowDialog() == DialogResult.OK)
        {
            _db.SaveProduct(p);
            LoadData();
        }
    }

    private void EditProduct()
    {
        var p = GetSelected();
        if (p == null) { MessageBox.Show("Выберите изделие."); return; }

        using var edit = new ProductEditForm(p, _db);
        if (edit.ShowDialog() == DialogResult.OK)
        {
            _db.SaveProduct(p);
            LoadData();
        }
    }

    private void DeleteProduct()
    {
        var p = GetSelected();
        if (p == null) { MessageBox.Show("Выберите изделие."); return; }
        if (MessageBox.Show("Удалить изделие?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;

        try
        {
            _db.DeleteProduct(p.Articul);
            LoadData();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Нельзя удалить", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void OpenConstructor()
    {
        var p = GetSelected();
        using var f = new ProductConstructorForm(p);
        f.ShowDialog();
        LoadData();
    }
}
