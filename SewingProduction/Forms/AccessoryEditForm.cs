using SewingProduction.Data;
using SewingProduction.Helpers;
using SewingProduction.Model;

namespace SewingProduction.Forms;

public class AccessoryEditForm : Form
{
    private readonly Accessory _acc;
    private readonly AppDbContext _db;

    private TextBox _txtArticul = null!;
    private TextBox _txtName = null!;
    private TextBox _txtType = null!;
    private NumericUpDown _numWidth = null!;
    private NumericUpDown _numLength = null!;
    private NumericUpDown _numPrice = null!;
    private TextBox _txtImage = null!;

    public AccessoryEditForm(Accessory acc, AppDbContext db)
    {
        _acc = acc;
        _db = db;

        Ui.ApplyDefaults(this,
            string.IsNullOrWhiteSpace(acc.Articul) ? "Новая фурнитура" : "Редактирование фурнитуры",
            new Size(620, 480),
            new Size(560, 440));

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
            ColumnCount = 2
        };
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 160));
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        Controls.Add(root);

        int r = 0;
        AddRow(root, ref r, "Артикул:", out _txtArticul, _acc.Articul);
        AddRow(root, ref r, "Наименование:", out _txtName, _acc.Name);
        AddRow(root, ref r, "Тип:", out _txtType, _acc.Type);

        _numWidth = AddNumRow(root, ref r, "Ширина:", (double)_acc.Width, 0.01m, 10000m);
        _numLength = AddNumRow(root, ref r, "Длина:", (double)(_acc.Length ?? 0), 0.01m, 10000m);
        _numPrice = AddNumRow(root, ref r, "Цена:", (double)_acc.Price, 0.01m, 1000000m);

        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        var lblImg = new Label { Text = "Изображение:", AutoSize = true, Anchor = AnchorStyles.Left };
        var imgPanel = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2 };
        imgPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        imgPanel.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        _txtImage = new TextBox { Dock = DockStyle.Fill, Text = _acc.ImagePath ?? "" };
        var btnBrowse = Ui.MakeButton("Выбрать...", (_, _) => BrowseImage(), primary: true);
        btnBrowse.Margin = new Padding(8, 0, 0, 0);
        imgPanel.Controls.Add(_txtImage, 0, 0);
        imgPanel.Controls.Add(btnBrowse, 1, 0);
        root.Controls.Add(lblImg, 0, r);
        root.Controls.Add(imgPanel, 1, r);
        r++;

        var buttons = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, AutoSize = true, WrapContents = false, Padding = new Padding(0, 14, 0, 0) };
        buttons.Controls.Add(Ui.MakeButton("Отмена", (_, _) => { DialogResult = DialogResult.Cancel; Close(); }));
        buttons.Controls.Add(Ui.MakeButton("OK", (_, _) => { Save(); DialogResult = DialogResult.OK; Close(); }, danger: true));

        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        root.Controls.Add(new Panel(), 0, r);
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.SetColumnSpan(buttons, 2);
        root.Controls.Add(buttons, 0, r + 1);

        AcceptButton = buttons.Controls.OfType<Button>().First(b => b.Text == "OK");
    }

    private void BrowseImage()
    {
        using var ofd = new OpenFileDialog { Filter = "Изображения|*.png;*.jpg;*.jpeg;*.bmp" };
        if (ofd.ShowDialog() != DialogResult.OK) return;

        var dest = Path.Combine(Application.StartupPath, "Resources", "Accessory", Path.GetFileName(ofd.FileName));
        Directory.CreateDirectory(Path.GetDirectoryName(dest)!);
        File.Copy(ofd.FileName, dest, true);
        _txtImage.Text = Path.GetFileName(ofd.FileName);
    }

    private static void AddRow(TableLayoutPanel root, ref int r, string label, out TextBox tb, string value)
    {
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        var lbl = new Label { Text = label, AutoSize = true, Anchor = AnchorStyles.Left };
        tb = new TextBox { Dock = DockStyle.Fill, Text = value ?? "" };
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
        _acc.Articul = _txtArticul.Text.Trim();
        _acc.Name = _txtName.Text.Trim();
        _acc.Type = string.IsNullOrWhiteSpace(_txtType.Text) ? "Прочее" : _txtType.Text.Trim();
        _acc.Width = _numWidth.Value;
        _acc.Length = _numLength.Value;
        _acc.Price = _numPrice.Value;
        _acc.ImagePath = string.IsNullOrWhiteSpace(_txtImage.Text) ? null : _txtImage.Text.Trim();
    }
}
