using Microsoft.AspNetCore.Mvc;

namespace ModShop.Controllers;

[ApiController]
[Route("orders")]
public sealed class OrderController : ControllerBase
{
    [HttpPost("{orderId:int}/submit")]
    public IActionResult Submit(int orderId)
    {
        return NoContent();
    }

    [HttpPost("{orderId:int}/cancel")]
    public IActionResult Cancel(int orderId)
    {
        return NoContent();
    }

    [HttpPut("{orderId:int}")]
    public IActionResult Edit(int orderId)
    {
        return NoContent();
    }

    [HttpPost("{orderId:int}/products")]
    public IActionResult AddItem(int orderId)
    {
        return Created();
    }

    [HttpPut("{orderId:int}/products/{iproductId:int}")]
    public IActionResult EditItem(int orderId, int productId)
    {
        return NoContent();
    }

    [HttpDelete("{orderId:int}/products/{productId:int}")]
    public IActionResult DeleteItem(int orderId, int productId)
    {
        return NoContent();
    }
}
