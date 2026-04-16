namespace MedicalSupplies.Api.Models;

public class Supply
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Category { get; set; } = "";
    public int StockQuantity { get; set; }
    public int ImportYear { get; set; }
}