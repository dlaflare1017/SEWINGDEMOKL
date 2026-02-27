using SewingProduction.Data;
using SewingProduction.Helpers;
using SewingProduction.Model;

namespace SewingProduction.Forms;

public class AccessoriesListForm : Form
{
    private readonly AppDbContext _db;
    private readonly bool _canEdit;

    private DataGridView _grid = null!;

    public AccessoriesListForm(AppDbContext db, bool canEdit = true)
    {
        _db = db;
        _canEdit = canEdit;
        Ui.ApplyDefaults(this, "Список фурнитуры", new Size(950, 650), new Size(780, 520));
        InitializeComponent();
        LoadData();
    }

    private void InitializeComponent()
    {
        var toolbar = Ui.MakeToolbar();
        if (_canEdit)
        {
            toolbar.Controls.Add(Ui.MakeButton("Добавить", (_, _) => AddAccessory(), primary: true));
            toolbar.Controls.Add(Ui.MakeButton("Изменить", (_, _) => EditAccessory(), primary: true));
            toolbar.Controls.Add(Ui.MakeButton("Удалить", (_, _) => DeleteAccessory(), danger: true));
        }
        else
        {
            toolbar.Controls.Add(new Label { Text = "Только просмотр", AutoSize = true, Padding = new Padding(0, 8, 0, 0) });
        }
        Controls.Add(toolbar);

        _grid = new DataGridView();
        Ui.StyleGrid(_grid);
        Controls.Add(_grid);

        Shown += (_, _) => _grid.ClearSelection();
    }

    private void LoadData() => _grid.DataSource = _db.GetAccessories();

    private Accessory? GetSelected() => _grid.CurrentRow?.DataBoundItem as Accessory;

    private void AddAccessory()
    {
        var a = new Accessory { Type = "Прочее" };
        using var edit = new AccessoryEditForm(a, _db);
        if (edit.ShowDialog() == DialogResult.OK)
        {
            _db.SaveAccessory(a);
            LoadData();
        }
    }

    private void EditAccessory()
    {
        var a = GetSelected();
        if (a == null) { MessageBox.Show("Выберите фурнитуру."); return; }

        using var edit = new AccessoryEditForm(a, _db);
        if (edit.ShowDialog() == DialogResult.OK)
        {
            _db.SaveAccessory(a);
            LoadData();
        }
    }

    private void DeleteAccessory()
    {
        var a = GetSelected();
        if (a == null) { MessageBox.Show("Выберите фурнитуру."); return; }
        if (MessageBox.Show("Удалить выбранную фурнитуру?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;

        try
        {
            _db.DeleteAccessory(a.Articul);
            LoadData();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Нельзя удалить", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
