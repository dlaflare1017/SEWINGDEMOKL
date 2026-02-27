namespace SewingProduction.Model;

public class Fabric
{
    public string Articul { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Color { get; set; }
    public string? Pattern { get; set; }
    public string? Composition { get; set; }
    public decimal Width { get; set; }
    public decimal Length { get; set; }
    public decimal Price { get; set; }
    public string? ImagePath { get; set; }
}
