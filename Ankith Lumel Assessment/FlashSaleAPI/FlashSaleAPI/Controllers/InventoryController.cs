using Microsoft.AspNetCore.Mvc;
using FlashSaleAPI.Services;
using FlashSaleAPI.Models;

namespace FlashSaleAPI.Controllers
{
    [ApiController]
    public class InventoryController : ControllerBase
    {
        private readonly InventoryService _service;

        public InventoryController(InventoryService service)
        {
            _service = service;
        }

        [HttpPost("/inventory/init")]
        public IActionResult Init([FromBody] InitInventoryRequest request)
        {
            _service.Initialize(request.TotalInventory);

            return Ok(new
            {
                message = "Inventory initialized",
                total_inventory = request.TotalInventory
            });
        }

        [HttpPost("/reserve")]
        public IActionResult Reserve([FromBody] ReserveRequest request)
        {
            var result = _service.Reserve(request.UserId);

            int status = (int)result.GetType()
                .GetProperty("status")
                ?.GetValue(result);

            return StatusCode(status, result);
        }

        [HttpGet("/status")]
        public IActionResult Status()
        {
            return Ok(_service.GetStatus());
        }
    }
}