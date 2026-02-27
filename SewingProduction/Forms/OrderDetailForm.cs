using SewingProduction.Data;
using SewingProduction.Helpers;

namespace SewingProduction.Forms;

public class OrderDetailForm : Form
{
    private readonly int _orderNumber;
    private readonly AppDbContext _db;
    private readonly bool _readOnly;

    public OrderDetailForm(int orderNumber, AppDbContext db, bool readOnly = false)
    {
        _orderNumber = orderNumber;
        _db = db;
        _readOnly = readOnly;
        Ui.ApplyDefaults(this, $"Заказ №{orderNumber}", new Size(700, 520), new Size(620, 480));
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;

        var orders = _db.GetOrders();
        var order = orders.FirstOrDefault(o => o.Number == orderNumber);
        if (order == null) return;
        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(14),
            ColumnCount = 1,
            RowCount = 3
        };
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        Controls.Add(root);

        var lbl = new Label
        {
            Text = $"Заказ №{order.Number}\nДата: {order.Date:dd.MM.yyyy}\nЭтап: {order.Stage}",
            AutoSize = true,
            Margin = new Padding(0, 0, 0, 10)
        };
        root.Controls.Add(lbl, 0, 0);

        var list = new ListBox { Dock = DockStyle.Fill };
        using (var conn = new Microsoft.Data.SqlClient.SqlConnection(AppDbContext.DefaultConnectionString))
        {
            conn.Open();
            var cmd = new Microsoft.Data.SqlClient.SqlCommand(
                "SELECT Артикул_изделия, Количество FROM Заказанные_изделия WHERE Номер_заказа = @n", conn);
            cmd.Parameters.AddWithValue("@n", orderNumber);
            using var r = cmd.ExecuteReader();
            while (r.Read()) list.Items.Add($"{r.GetString(0)} — {r.GetInt32(1)} шт.");
        }
        root.Controls.Add(list, 0, 1);

        var buttons = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.RightToLeft,
            AutoSize = true,
            WrapContents = false,
            Padding = new Padding(0, 12, 0, 0)
        };
        buttons.Controls.Add(Ui.MakeButton("Закрыть", (_, _) => Close(), primary: true));
        root.Controls.Add(buttons, 0, 2);
    }
}
