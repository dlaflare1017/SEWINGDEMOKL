using SewingProduction.Data;
using SewingProduction.Helpers;
using SewingProduction.Model;

namespace SewingProduction.Forms;

public class OrdersListForm : Form
{
    private readonly AppDbContext _db;
    private DataGridView _grid = null!;

    public OrdersListForm(AppDbContext db)
    {
        _db = db;
        Text = "Заказы";
        Size = new Size(700, 450);
        StartPosition = FormStartPosition.CenterParent;
        BackColor = AppColors.Accent2;

        _grid = new DataGridView
        {
            Dock = DockStyle.Fill,
            AllowUserToAddRows = false,
            ReadOnly = true,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            BackgroundColor = Color.White,
            RowHeadersVisible = false
        };
        _grid.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle { BackColor = AppColors.Accent2 };
        _grid.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle { BackColor = AppColors.Primary1 };
        _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _grid.DoubleClick += (_, _) => { if (_grid.CurrentRow?.DataBoundItem is Order o) { using var f = new OrderDetailForm(o.Number, _db); f.ShowDialog(); } };
        Controls.Add(_grid);
        _grid.DataSource = _db.GetOrders();
    }
}
