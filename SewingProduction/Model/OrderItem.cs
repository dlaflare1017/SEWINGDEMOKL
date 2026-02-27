namespace SewingProduction.Model;

public class OrderItem
{
    public int OrderNumber { get; set; }
    public string ProductArticul { get; set; } = string.Empty;
    public int Quantity { get; set; }
}
