namespace SewingProduction.Model;

public class Accessory
{
    public string Articul { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public decimal Width { get; set; }
    public decimal? Length { get; set; }
    public decimal? Weight { get; set; }
    public decimal Price { get; set; }
    public string? ImagePath { get; set; }
}
