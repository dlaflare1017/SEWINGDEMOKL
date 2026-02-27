using SewingProduction.Data;
using SewingProduction.Helpers;
using SewingProduction.Model;

namespace SewingProduction.Forms;

public class FabricEditForm : Form
{
    private readonly Fabric _fabric;
    private readonly AppDbContext _db;

    private TextBox _txtArticul = null!;
    private TextBox _txtName = null!;
    private TextBox _txtColor = null!;
    private TextBox _txtPattern = null!;
    private TextBox _txtComposition = null!;
    private NumericUpDown _numWidth = null!;
    private NumericUpDown _numLength = null!;
    private NumericUpDown _numPrice = null!;
    private TextBox _txtImage = null!;

    public FabricEditForm(Fabric fabric, AppDbContext db)
    {
        _fabric = fabric;
        _db = db;

        Ui.ApplyDefaults(this,
            fabric.Articul == "" ? "Новая ткань" : "Редактирование ткани",
            new Size(620, 520),
            new Size(560, 480));

        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;

        BuildUi();
    }

    private void BuildUi()
    {
        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(14),
            ColumnCount = 2,
            AutoSize = false
        };
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 160));
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        Controls.Add(root);

        int r = 0;
        AddRow(root, ref r, "Артикул:", out _txtArticul, _fabric.Articul);
        AddRow(root, ref r, "Наименование:", out _txtName, _fabric.Name);
        AddRow(root, ref r, "Цвет:", out _txtColor, _fabric.Color ?? "");
        AddRow(root, ref r, "Рисунок:", out _txtPattern, _fabric.Pattern ?? "");
        AddRow(root, ref r, "Состав:", out _txtComposition, _fabric.Composition ?? "");

        _numWidth = AddNumRow(root, ref r, "Ширина:", (double)_fabric.Width, 0.01m, 10000m);
        _numLength = AddNumRow(root, ref r, "Длина:", (double)_fabric.Length, 0.01m, 10000m);
        _numPrice = AddNumRow(root, ref r, "Цена:", (double)_fabric.Price, 0.01m, 1000000m);

   
        var lblImg = new Label { Text = "Изображение:", AutoSize = true, Anchor = AnchorStyles.Left };
        var imgPanel = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2 };
        imgPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        imgPanel.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        _txtImage = new TextBox { Dock = DockStyle.Fill, Text = _fabric.ImagePath ?? "" };
        var btnBrowse = Ui.MakeButton("Выбрать...", (_, _) => BrowseImage(), primary: true);
        btnBrowse.Margin = new Padding(8, 0, 0, 0);
        imgPanel.Controls.Add(_txtImage, 0, 0);
        imgPanel.Controls.Add(btnBrowse, 1, 0);

        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.Controls.Add(lblImg, 0, r);
        root.Controls.Add(imgPanel, 1, r);
        r++;

        var buttons = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.RightToLeft,
            AutoSize = true,
            WrapContents = false,
            Padding = new Padding(0, 16, 0, 0)
        };
        buttons.Controls.Add(Ui.MakeButton("Отмена", (_, _) => { DialogResult = DialogResult.Cancel; Close(); }));
        buttons.Controls.Add(Ui.MakeButton("Сохранить", (_, _) => { Save(); DialogResult = DialogResult.OK; Close(); }, danger: true));

      
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        var spacer = new Panel { Dock = DockStyle.Fill };
        root.Controls.Add(spacer, 0, r);
        root.SetColumnSpan(spacer, 2);
        r++;

    
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.SetColumnSpan(buttons, 2);
        root.Controls.Add(buttons, 0, r);

        AcceptButton = buttons.Controls.OfType<Button>().First(b => b.Text == "Сохранить");
    }

    private void BrowseImage()
    {
        using var ofd = new OpenFileDialog { Filter = "Изображения|*.png;*.jpg;*.jpeg;*.bmp" };
        if (ofd.ShowDialog() != DialogResult.OK) return;

        var dest = Path.Combine(Application.StartupPath, "Resources", "Fabric", Path.GetFileName(ofd.FileName));
        Directory.CreateDirectory(Path.GetDirectoryName(dest)!);
        File.Copy(ofd.FileName, dest, true);
        _txtImage.Text = Path.GetFileName(ofd.FileName);
    }

    private static void AddRow(TableLayoutPanel root, ref int r, string label, out TextBox tb, string value)
    {
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        var lbl = new Label { Text = label, AutoSize = true, Anchor = AnchorStyles.Left };
        tb = new TextBox { Dock = DockStyle.Fill, Text = value };
        root.Controls.Add(lbl, 0, r);
        root.Controls.Add(tb, 1, r);
        r++;
    }

    private static NumericUpDown AddNumRow(TableLayoutPanel root, ref int r, string label, double value, decimal inc, decimal max)
    {
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        var lbl = new Label { Text = label, AutoSize = true, Anchor = AnchorStyles.Left };

        var n = new NumericUpDown
        {
            Dock = DockStyle.Left,
            Width = 180,
            DecimalPlaces = 2,
            Increment = inc,
            Minimum = 0,
            Maximum = max
        };

        var v = (decimal)value;
        if (v < n.Minimum) v = n.Minimum;
        if (v > n.Maximum) v = n.Maximum;
        n.Value = v;

        root.Controls.Add(lbl, 0, r);
        root.Controls.Add(n, 1, r);
        r++;
        return n;
    }

    private void Save()
    {
        _fabric.Articul = _txtArticul.Text.Trim();
        _fabric.Name = _txtName.Text.Trim();
        _fabric.Color = string.IsNullOrWhiteSpace(_txtColor.Text) ? null : _txtColor.Text.Trim();
        _fabric.Pattern = string.IsNullOrWhiteSpace(_txtPattern.Text) ? null : _txtPattern.Text.Trim();
        _fabric.Composition = string.IsNullOrWhiteSpace(_txtComposition.Text) ? null : _txtComposition.Text.Trim();
        _fabric.Width = _numWidth.Value;
        _fabric.Length = _numLength.Value;
        _fabric.Price = _numPrice.Value;
        _fabric.ImagePath = string.IsNullOrWhiteSpace(_txtImage.Text) ? null : _txtImage.Text.Trim();
    }
}
