namespace SewingProduction.Model;

public class FabricStock
{
    public string RollId { get; set; } = string.Empty;
    public string FabricArticul { get; set; } = string.Empty;
    public decimal Width { get; set; }
    public decimal Length { get; set; }
}
