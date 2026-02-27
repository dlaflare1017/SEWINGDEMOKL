using SewingProduction.Data;
using SewingProduction.Helpers;
using SewingProduction.Model;

namespace SewingProduction.Forms;

public class FabricsListForm : Form
{
    private readonly AppDbContext _db;
    private readonly bool _canEdit;

    private DataGridView _grid = null!;

    public FabricsListForm(AppDbContext db, bool canEdit = true)
    {
        _db = db;
        _canEdit = canEdit;
        Ui.ApplyDefaults(this, "Список тканей", new Size(950, 650), new Size(780, 520));
        FormBorderStyle = FormBorderStyle.Sizable;

        InitializeComponent();
        LoadData();
    }

    private void InitializeComponent()
    {
        var toolbar = Ui.MakeToolbar();

        if (_canEdit)
        {
            toolbar.Controls.Add(Ui.MakeButton("Добавить", (_, _) => AddFabric(), primary: true));
            toolbar.Controls.Add(Ui.MakeButton("Изменить", (_, _) => EditFabric(), primary: true));
            toolbar.Controls.Add(Ui.MakeButton("Удалить", (_, _) => DeleteFabric(), danger: true));
        }
        else
        {
            var hint = new Label
            {
                Text = "Только просмотр",
                AutoSize = true,
                Padding = new Padding(0, 8, 0, 0)
            };
            toolbar.Controls.Add(hint);
        }

        Controls.Add(toolbar);

        _grid = new DataGridView();
        Ui.StyleGrid(_grid);
        Controls.Add(_grid);

        Shown += (_, _) => _grid.ClearSelection();
    }

    private void LoadData()
    {
        _grid.DataSource = _db.GetFabrics();
    }

    private Fabric? GetSelected() => _grid.CurrentRow?.DataBoundItem as Fabric;

    private void AddFabric()
    {
        var f = new Fabric();
        using var edit = new FabricEditForm(f, _db);
        if (edit.ShowDialog() == DialogResult.OK)
        {
            _db.SaveFabric(f);
            LoadData();
        }
    }

    private void EditFabric()
    {
        var f = GetSelected();
        if (f == null)
        {
            MessageBox.Show("Выберите ткань.");
            return;
        }

        using var edit = new FabricEditForm(f, _db);
        if (edit.ShowDialog() == DialogResult.OK)
        {
            _db.SaveFabric(f);
            LoadData();
        }
    }

    private void DeleteFabric()
    {
        var f = GetSelected();
        if (f == null)
        {
            MessageBox.Show("Выберите ткань.");
            return;
        }

        if (MessageBox.Show("Удалить выбранную ткань?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;

        try
        {
            _db.DeleteFabric(f.Articul);
            LoadData();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Нельзя удалить", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
