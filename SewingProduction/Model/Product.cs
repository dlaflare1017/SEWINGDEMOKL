namespace SewingProduction.Model;

public class Product
{
    public string Articul { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public decimal Width { get; set; }
    public decimal Length { get; set; }
    public string? ImagePath { get; set; }
    public string? Comment { get; set; }
}
