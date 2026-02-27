using System.Drawing.Drawing2D;
using SewingProduction.Data;
using SewingProduction.Helpers;
using SewingProduction.Model;

namespace SewingProduction.Forms;

public class ProductConstructorForm : Form
{
    private readonly AppDbContext _db = new(AppDbContext.DefaultConnectionString);
    private readonly Product? _existingProduct;

    private Panel _previewPanel = null!;
    private NumericUpDown _numWidth = null!;
    private NumericUpDown _numHeight = null!;
    private ComboBox _comboFabric = null!;
    private ComboBox _comboTrim = null!;
    private ListBox _listAccessories = null!;

    private readonly List<PlacedAccessory> _placed = new();
    private Fabric? _selectedFabric;
    private Trim? _selectedTrim;
    private Bitmap? _fabricImage;

    public ProductConstructorForm(Product? existingProduct)
    {
        _existingProduct = existingProduct;
        Ui.ApplyDefaults(this, "Конструктор изделий", new Size(1100, 720), new Size(900, 600));

        InitializeComponent();
    }

    private void InitializeComponent()
    {
        var left = new Panel
        {
            Dock = DockStyle.Left,
            Width = 380,
            Padding = new Padding(12),
            BackColor = AppColors.Primary1
        };

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            ColumnCount = 1
        };
        left.Controls.Add(layout);

        
        layout.Controls.Add(MakeLabel("Ширина (см):"));
        _numWidth = new NumericUpDown
        {
            Width = 160,
            Minimum = 10,
            Maximum = 500,
            DecimalPlaces = 0,
            Value = _existingProduct != null ? (decimal)_existingProduct.Width : 100,
            Margin = new Padding(0, 0, 0, 12)
        };
        _numWidth.ValueChanged += (_, _) => _previewPanel?.Invalidate();
        layout.Controls.Add(_numWidth);

        layout.Controls.Add(MakeLabel("Высота (см):"));
        _numHeight = new NumericUpDown
        {
            Width = 160,
            Minimum = 10,
            Maximum = 500,
            DecimalPlaces = 0,
            Value = _existingProduct != null ? (decimal)_existingProduct.Length : 80,
            Margin = new Padding(0, 0, 0, 12)
        };
        _numHeight.ValueChanged += (_, _) => _previewPanel?.Invalidate();
        layout.Controls.Add(_numHeight);

       
        layout.Controls.Add(MakeLabel("Ткань:"));
        _comboFabric = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            Dock = DockStyle.Top,
            Width = 330,
            Margin = new Padding(0, 0, 0, 6)
        };
        var fabrics = _db.GetFabrics();
        _comboFabric.Items.Add("— не выбрано —");
        foreach (var f in fabrics) _comboFabric.Items.Add(f);
        _comboFabric.DisplayMember = "Name";
        _comboFabric.SelectedIndex = 0;
        _comboFabric.SelectedIndexChanged += (_, _) =>
        {
            if (_comboFabric.SelectedIndex <= 0) { _selectedFabric = null; _fabricImage = null; }
            else { _selectedFabric = (Fabric)_comboFabric.SelectedItem!; LoadFabricImage(); }
            _previewPanel?.Invalidate();
        };
        layout.Controls.Add(_comboFabric);

        var btnAddFabric = Ui.MakeButton("Добавить свой вариант (файл)", (_, _) => AddCustomFabric(), primary: false);
        btnAddFabric.Margin = new Padding(0, 0, 0, 16);
        layout.Controls.Add(btnAddFabric);

       
        layout.Controls.Add(MakeLabel("Окантовка:"));
        _comboTrim = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            Dock = DockStyle.Top,
            Width = 330,
            Margin = new Padding(0, 0, 0, 16)
        };
        var trims = _db.GetTrims();
        _comboTrim.Items.Add("— не выбрано —");
        foreach (var t in trims) _comboTrim.Items.Add(t);
        _comboTrim.DisplayMember = "Name";
        _comboTrim.SelectedIndex = 0;
        _comboTrim.SelectedIndexChanged += (_, _) =>
        {
            _selectedTrim = _comboTrim.SelectedIndex > 0 ? (Trim)_comboTrim.SelectedItem! : null;
            _previewPanel?.Invalidate();
        };
        layout.Controls.Add(_comboTrim);

       
        layout.Controls.Add(MakeLabel("Фурнитура (drag&drop):"));
        _listAccessories = new ListBox
        {
            Dock = DockStyle.Top,
            Width = 330,
            Height = 200,
            DisplayMember = "Name",
            Margin = new Padding(0, 0, 0, 8)
        };
        foreach (var a in _db.GetAccessories()) _listAccessories.Items.Add(a);
        _listAccessories.MouseDown += ListAccessories_MouseDown;
        layout.Controls.Add(_listAccessories);

        var btnAddAcc = Ui.MakeButton("Добавить свою фурнитуру (файл)", (_, _) => AddCustomAccessory(), primary: false);
        layout.Controls.Add(btnAddAcc);

        Controls.Add(left);


        var right = new Panel { Dock = DockStyle.Fill, Padding = new Padding(12) };
        var lblPreview = new Label
        {
            Text = "                                                                                                                                 Предпросмотр изделия",
            AutoSize = true,
            Font = new Font(Font, FontStyle.Bold),
            Margin = new Padding(0, 0, 0, 8)
        };
        right.Controls.Add(lblPreview);

        _previewPanel = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle
        };
        _previewPanel.Paint += PreviewPanel_Paint;
        _previewPanel.AllowDrop = true;
        _previewPanel.DragEnter += PreviewPanel_DragEnter;
        _previewPanel.DragDrop += PreviewPanel_DragDrop;
        _previewPanel.MouseDown += PreviewPanel_MouseDown;
        _previewPanel.MouseMove += PreviewPanel_MouseMove;
        _previewPanel.MouseUp += PreviewPanel_MouseUp;
        _previewPanel.MouseWheel += PreviewPanel_MouseWheel;
        _previewPanel.Resize += (_, _) => _previewPanel.Invalidate();

        right.Controls.Add(_previewPanel);
        Controls.Add(right);

        var btnSave = new Button
        {
            Text = "Сохранить как изделие",
            Dock = DockStyle.Bottom,
            Height = 52,
            BackColor = AppColors.Primary2,
            ForeColor = AppColors.TextOnDark,
            FlatStyle = FlatStyle.Flat
        };
        btnSave.FlatAppearance.BorderSize = 0;
        btnSave.Click += BtnSave_Click;
        Controls.Add(btnSave);
    }

    private static Label MakeLabel(string text)
        => new Label { Text = text, AutoSize = true, Margin = new Padding(0, 0, 0, 4) };

    private void LoadFabricImage()
    {
        _fabricImage?.Dispose();
        _fabricImage = null;
        if (_selectedFabric?.ImagePath == null) return;
        var path = Path.Combine(Application.StartupPath, "Resources", "Fabric", _selectedFabric.ImagePath);
        if (File.Exists(path))
            try { _fabricImage = new Bitmap(path); } catch { }
    }

    private void AddCustomFabric()
    {
        using var ofd = new OpenFileDialog { Filter = "Изображения|*.png;*.jpg;*.jpeg;*.bmp" };
        if (ofd.ShowDialog() != DialogResult.OK) return;

        var dest = Path.Combine(Application.StartupPath, "Resources", "Fabric", Path.GetFileName(ofd.FileName));
        Directory.CreateDirectory(Path.GetDirectoryName(dest)!);
        File.Copy(ofd.FileName, dest, true);

        var f = new Fabric
        {
            Articul = "CUST-" + Guid.NewGuid().ToString("N")[..8],
            Name = "Свой вариант ткани",
            Width = 150,
            Length = 100,
            Price = 0,
            ImagePath = Path.GetFileName(ofd.FileName)
        };
        _db.SaveFabric(f);
        _comboFabric.Items.Add(f);
        _comboFabric.SelectedItem = f;
    }

    private void AddCustomAccessory()
    {
        using var ofd = new OpenFileDialog { Filter = "Изображения|*.png;*.jpg;*.jpeg;*.bmp" };
        if (ofd.ShowDialog() != DialogResult.OK) return;

        var dest = Path.Combine(Application.StartupPath, "Resources", "Accessory", Path.GetFileName(ofd.FileName));
        Directory.CreateDirectory(Path.GetDirectoryName(dest)!);
        File.Copy(ofd.FileName, dest, true);

        var a = new Accessory
        {
            Articul = "CUST-" + Guid.NewGuid().ToString("N")[..8],
            Name = "Свой вариант фурнитуры",
            Type = "Прочее",
            Width = 2,
            Length = 2,
            Price = 0,
            ImagePath = Path.GetFileName(ofd.FileName)
        };
        _db.SaveAccessory(a);
        _listAccessories.Items.Add(a);
    }

    private void ListAccessories_MouseDown(object? sender, MouseEventArgs e)
    {
        if (_listAccessories.SelectedItem is not Accessory acc) return;
        _listAccessories.DoDragDrop(acc, DragDropEffects.Copy);
    }

    private void PreviewPanel_DragEnter(object? sender, DragEventArgs e)
    {
        if (e.Data?.GetData(typeof(Accessory)) is Accessory) e.Effect = DragDropEffects.Copy;
    }

    private void PreviewPanel_DragDrop(object? sender, DragEventArgs e)
    {
        if (e.Data?.GetData(typeof(Accessory)) is not Accessory acc) return;
        var pt = _previewPanel.PointToClient(new Point(e.X, e.Y));
        var rect = GetProductRect();
        if (!rect.Contains(pt)) return;

        _placed.Add(new PlacedAccessory
        {
            Accessory = acc,
            X = pt.X - rect.X,
            Y = pt.Y - rect.Y,
            Width = (float)acc.Width * 5,
            Height = (float)(acc.Length ?? acc.Width) * 5,
            Angle = 0
        });
        _previewPanel.Invalidate();
    }

    private PlacedAccessory? _dragging;
    private int _dragStartX, _dragStartY;

    private void PreviewPanel_MouseDown(object? sender, MouseEventArgs e)
    {
        for (var i = _placed.Count - 1; i >= 0; i--)
        {
            var p = _placed[i];
            if (GetPlacedRect(p).Contains(e.Location))
            {
                _dragging = p;
                _dragStartX = e.X - (int)p.X;
                _dragStartY = e.Y - (int)p.Y;
                return;
            }
        }
        _dragging = null;
    }

    private void PreviewPanel_MouseMove(object? sender, MouseEventArgs e)
    {
        if (_dragging == null) return;

        var rect = GetProductRect();
        var nx = e.X - _dragStartX - rect.X;
        var ny = e.Y - _dragStartY - rect.Y;

        _dragging.X = Math.Max(0, Math.Min(rect.Width - _dragging.Width, nx));
        _dragging.Y = Math.Max(0, Math.Min(rect.Height - _dragging.Height, ny));

        _previewPanel.Invalidate();
    }

    private void PreviewPanel_MouseUp(object? sender, MouseEventArgs e) => _dragging = null;

    private void PreviewPanel_MouseWheel(object? sender, MouseEventArgs e)
    {
        PlacedAccessory? target = null;
        foreach (var p in _placed)
            if (GetPlacedRect(p).Contains(e.Location)) { target = p; break; }

        if (target == null) return;

        target.Angle += e.Delta > 0 ? 15 : -15;
        if (target.Angle >= 360) target.Angle -= 360;
        if (target.Angle < 0) target.Angle += 360;

        _previewPanel.Invalidate();
    }

    private Rectangle GetProductRect()
    {
        if (_previewPanel.Width <= 0 || _previewPanel.Height <= 0) return Rectangle.Empty;

        var w = (float)_numWidth.Value;
        var h = (float)_numHeight.Value;

        var scale = Math.Min((_previewPanel.Width - 20) / w, (_previewPanel.Height - 20) / h);
        var rectW = (int)(w * scale);
        var rectH = (int)(h * scale);
        var x = (_previewPanel.Width - rectW) / 2;
        var y = (_previewPanel.Height - rectH) / 2;
        return new Rectangle(x, y, rectW, rectH);
    }

    private Rectangle GetPlacedRect(PlacedAccessory p)
    {
        var r = GetProductRect();
        return new Rectangle(r.X + (int)p.X, r.Y + (int)p.Y, (int)p.Width, (int)p.Height);
    }

    private void PreviewPanel_Paint(object? sender, PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        var rect = GetProductRect();
        if (rect.Width <= 0) return;

        if (_fabricImage != null)
            g.DrawImage(_fabricImage, rect);
        else if (_selectedFabric != null)
            using (var br = new SolidBrush(Color.FromArgb(220, 220, 240)))
                g.FillRectangle(br, rect);
        else
            using (var br = new SolidBrush(Color.WhiteSmoke))
                g.FillRectangle(br, rect);

        using (var pen = new Pen(_selectedTrim != null ? Color.DarkGray : Color.LightGray, 2))
            g.DrawRectangle(pen, rect);

        foreach (var p in _placed)
        {
            var r = new Rectangle(rect.X + (int)p.X, rect.Y + (int)p.Y, (int)p.Width, (int)p.Height);
            var path = Path.Combine(Application.StartupPath, "Resources", "Accessory", p.Accessory.ImagePath ?? "");

            if (Math.Abs(p.Angle) > 0.1f)
            {
                g.TranslateTransform(r.X + r.Width / 2f, r.Y + r.Height / 2f);
                g.RotateTransform(p.Angle);
                g.TranslateTransform(-r.Width / 2f, -r.Height / 2f);

                if (!string.IsNullOrEmpty(p.Accessory.ImagePath) && File.Exists(path))
                    try { g.DrawImage(new Bitmap(path), 0, 0, (int)p.Width, (int)p.Height); } catch { }
                else
                    using (var br = new SolidBrush(Color.Gray))
                        g.FillRectangle(br, 0, 0, (int)p.Width, (int)p.Height);

                g.DrawRectangle(Pens.Black, 0, 0, (int)p.Width, (int)p.Height);
                g.ResetTransform();
            }
            else
            {
                if (!string.IsNullOrEmpty(p.Accessory.ImagePath) && File.Exists(path))
                    try { g.DrawImage(new Bitmap(path), r); } catch { }
                else
                    using (var br = new SolidBrush(Color.Gray))
                        g.FillRectangle(br, r);

                g.DrawRectangle(Pens.Black, r);
            }
        }
    }

    private void BtnSave_Click(object? sender, EventArgs e)
    {
        using var prompt = new SaveProductDialog();
        if (prompt.ShowDialog() != DialogResult.OK) return;

        var p = new Product
        {
            Articul = prompt.Articul,
            Name = prompt.ProductName,
            Width = _numWidth.Value,
            Length = _numHeight.Value,
            Comment = "Изделие из конструктора"
        };

        _db.SaveProduct(p);
        MessageBox.Show("Изделие сохранено.");
        DialogResult = DialogResult.OK;
        Close();
    }

    private sealed class SaveProductDialog : Form
    {
        private TextBox _txtArt = null!;
        private TextBox _txtName = null!;

        public string Articul => _txtArt.Text.Trim();
        public string ProductName => _txtName.Text.Trim();

        public SaveProductDialog()
        {
            Ui.ApplyDefaults(this, "Сохранение изделия", new Size(520, 240), new Size(480, 220));
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;

            var root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(14),
                ColumnCount = 2
            };
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120));
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            Controls.Add(root);

            root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            root.Controls.Add(new Label { Text = "Артикул:", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 0);
            _txtArt = new TextBox { Dock = DockStyle.Fill };
            root.Controls.Add(_txtArt, 1, 0);

            root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            root.Controls.Add(new Label { Text = "Название:", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 1);
            _txtName = new TextBox { Dock = DockStyle.Fill };
            root.Controls.Add(_txtName, 1, 1);

            var buttons = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, AutoSize = true, WrapContents = false, Padding = new Padding(0, 14, 0, 0) };
            buttons.Controls.Add(Ui.MakeButton("Отмена", (_, _) => { DialogResult = DialogResult.Cancel; Close(); }));
            buttons.Controls.Add(Ui.MakeButton("Сохранить", (_, _) =>
            {
                if (string.IsNullOrWhiteSpace(Articul) || string.IsNullOrWhiteSpace(ProductName))
                {
                    MessageBox.Show("Заполните артикул и название.");
                    return;
                }
                DialogResult = DialogResult.OK;
                Close();
            }, danger: true));

            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            root.Controls.Add(new Panel(), 0, 2);
            root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            root.SetColumnSpan(buttons, 2);
            root.Controls.Add(buttons, 0, 3);

            AcceptButton = buttons.Controls.OfType<Button>().First(b => b.Text == "Сохранить");
        }
    }

    private sealed class PlacedAccessory
    {
        public required Accessory Accessory { get; init; }
        public float X { get; set; }
        public float Y { get; set; }
        public float Width { get; set; }
        public float Height { get; set; }
        public float Angle { get; set; }
    }
}
