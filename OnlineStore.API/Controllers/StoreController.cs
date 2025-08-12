using Microsoft.AspNetCore.Mvc;
using OnlineStore.Domain.Models;
using OnlineStore.Services.Interfaces;

namespace OnlineStore.API.Controllers;

[ApiController]
[Route("[controller]")]
public class StoreController : ControllerBase
{
    private readonly ILogger<StoreController> _logger;
    private readonly IStoreService _storeService;

    public StoreController(ILogger<StoreController> logger, IStoreService storeService)
    {
        _logger = logger;
        _storeService = storeService;
    }

    [HttpPost("add")]
    public IActionResult AddItem([FromBody] AddItemRequest request)
    {
        try
        {
            _storeService.AddItem(request.ProductId, request.Quantity);
            return Ok();
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPost("add-multiple")]
    public IActionResult AddItems([FromBody] List<AddItemRequest> items)
    {
        _storeService.AddItems(items);
        return Ok();
    }

    [HttpDelete("remove/{itemId}")]
    public IActionResult RemoveItem(string itemId)
    {
        _storeService.RemoveItem(itemId);
        return Ok();
    }

    [HttpPost("discount")]
    public IActionResult ApplyDiscount([FromBody] DiscountCode code)
    {
        _storeService.ApplyDiscountCode(code);
        return Ok();
    }

    [HttpGet("total")]
    public IActionResult GetTotal()
    {
        var total = _storeService.GetTotal(includeVAT: false);
        return Ok(total);
    }

    [HttpGet("total-inc-vat")]
    public IActionResult GetTotalIncludingVat()
    {
        var total = _storeService.GetTotal(includeVAT: true);
        return Ok(total);
    }

    [HttpGet("shipping")]
    public IActionResult GetShippingCost()
    {
        var cost = _storeService.GetShippingCost();
        return Ok(cost);
    }
}
