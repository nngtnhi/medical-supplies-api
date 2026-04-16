using MedicalSupplies.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace MedicalSupplies.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SuppliesController : ControllerBase
{
    private readonly SupplyService _supplyService;

    public SuppliesController(SupplyService supplyService)
    {
        _supplyService = supplyService;
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        var supplies = _supplyService.GetAll()
            .Select(s => new
            {
                s.Id,
                s.Name,
                s.Category,
                s.StockQuantity,
                s.ImportYear,
                Status = _supplyService.GetStockStatus(s.StockQuantity)
            });

        return Ok(supplies);
    }

    [HttpGet("stats")]
    public IActionResult GetStats()
    {
        return Ok(_supplyService.GetStats());
    }
}