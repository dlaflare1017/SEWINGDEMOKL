namespace SewingProduction.Model;

public class Order
{
    public int Number { get; set; }
    public DateTime Date { get; set; }
    public string Stage { get; set; } = string.Empty;
    public string CustomerLogin { get; set; } = string.Empty;
    public string? ManagerLogin { get; set; }
    public decimal? Cost { get; set; }
}
