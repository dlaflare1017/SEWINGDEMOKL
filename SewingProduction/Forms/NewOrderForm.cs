using SewingProduction.Data;
using SewingProduction.Helpers;
using SewingProduction.Model;

namespace SewingProduction.Forms;

public class NewOrderForm : Form
{
    private readonly string _customerLogin;
    private readonly AppDbContext _db;

    private ListBox _listProducts = null!;
    private ListBox _listItems = null!;
    private NumericUpDown _numQty = null!;

    private List<Product> _products = new();
    private readonly List<(string articul, int qty)> _items = new();

    public NewOrderForm(string customerLogin, AppDbContext db)
    {
        _customerLogin = customerLogin;
        _db = db;

        Ui.ApplyDefaults(this, "Новый заказ", new Size(720, 520), new Size(640, 480));
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;

        _products = _db.GetProducts();
        InitializeUi();
    }

    private void InitializeUi()
    {
        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(12),
            ColumnCount = 2,
            RowCount = 3
        };
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55));
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45));
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        Controls.Add(root);

        var topLeft = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, AutoSize = true };
        topLeft.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        topLeft.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        topLeft.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));

        var lblProd = new Label { Text = "Изделие:", AutoSize = true, Padding = new Padding(0, 0, 0, 4) };
        var leftPanel = new Panel { Dock = DockStyle.Fill };

        _listProducts = new ListBox { Dock = DockStyle.Fill };
        foreach (var p in _products)
            _listProducts.Items.Add($"{p.Name} — {p.Articul}");
        leftPanel.Controls.Add(_listProducts);

        var qtyPanel = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false, AutoSize = true };
        qtyPanel.Controls.Add(new Label { Text = "Количество:", AutoSize = true, Padding = new Padding(0, 0, 0, 4) });
        _numQty = new NumericUpDown { Width = 120, Minimum = 1, Maximum = 9999, Value = 1 };
        qtyPanel.Controls.Add(_numQty);

        var btnAdd = Ui.MakeButton("Добавить", (_, _) => AddSelected(), primary: true);
        qtyPanel.Controls.Add(btnAdd);

        root.Controls.Add(lblProd, 0, 0);
        root.SetColumnSpan(lblProd, 2);

        root.Controls.Add(leftPanel, 0, 1);
        root.Controls.Add(qtyPanel, 1, 1);


        var rightBox = new GroupBox { Text = "Состав заказа", Dock = DockStyle.Fill, Padding = new Padding(10) };
        _listItems = new ListBox { Dock = DockStyle.Fill };
        rightBox.Controls.Add(_listItems);


        root.Controls.Remove(qtyPanel);
        var rightCol = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2 };
        rightCol.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        rightCol.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        rightCol.Controls.Add(qtyPanel, 0, 0);
        rightCol.Controls.Add(rightBox, 0, 1);
        root.Controls.Add(rightCol, 1, 1);


        var bottom = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, AutoSize = true, WrapContents = false, Padding = new Padding(0, 10, 0, 0) };
        bottom.Controls.Add(Ui.MakeButton("Отмена", (_, _) => { DialogResult = DialogResult.Cancel; Close(); }));
        bottom.Controls.Add(Ui.MakeButton("Создать заказ", (_, _) => CreateOrder(), danger: true));
        root.Controls.Add(bottom, 0, 2);
        root.SetColumnSpan(bottom, 2);


        leftPanel.MinimumSize = new Size(300, 280);
    }

    private void AddSelected()
    {
        if (_listProducts.SelectedIndex < 0)
        {
            MessageBox.Show("Выберите изделие.");
            return;
        }

        var art = _products[_listProducts.SelectedIndex].Articul;
        var q = (int)_numQty.Value;
        _items.Add((art, q));
        RefreshItems();
    }

    private void RefreshItems()
    {
        _listItems.Items.Clear();
        foreach (var (art, qty) in _items)
            _listItems.Items.Add($"{art} x {qty}");
    }

    private void CreateOrder()
    {
        if (_items.Count == 0)
        {
            MessageBox.Show("Добавьте хотя бы одно изделие.");
            return;
        }

        var orderNum = _db.CreateOrder(_customerLogin, null);
        foreach (var (art, qty) in _items)
            _db.AddOrderItem(orderNum, art, qty);

        MessageBox.Show($"Заказ №{orderNum} создан.");
        DialogResult = DialogResult.OK;
        Close();
    }
}
