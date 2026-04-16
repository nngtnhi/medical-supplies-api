using MedicalSupplies.Api.Models;

namespace MedicalSupplies.Api.Services;

public class SupplyService
{
    private readonly List<Supply> _supplies =
    [
        new Supply { Id = 1, Name = "Paracetamol 500mg", Category = "Pain Relief", StockQuantity = 10, ImportYear = 2024 },
        new Supply { Id = 2, Name = "Surgical Mask", Category = "PPE", StockQuantity = 3, ImportYear = 2025 },
        new Supply { Id = 3, Name = "Vitamin C", Category = "Supplements", StockQuantity = 0, ImportYear = 2023 },
        new Supply { Id = 4, Name = "Blood Pressure Monitor", Category = "Equipment", StockQuantity = 7, ImportYear = 2024 }
    ];

    public List<Supply> GetAll() => _supplies;

    public object GetStats()
    {
        var totalTypes = _supplies.Count;
        var totalQuantity = _supplies.Sum(s => s.StockQuantity);
        var availableItems = _supplies.Count(s => s.StockQuantity > 0);
        
        return new
        {
            TotalSupplyTypes = totalTypes,
            TotalStockQuantity = totalQuantity,
            AvailableSupplies = availableItems
        };
    }

    public string GetStockStatus(int stockQuantity)
    {
        if (stockQuantity <= 0) return "Out of stock";
        if (stockQuantity <= 5) return "Low stock";
        return "Available";
    }
}