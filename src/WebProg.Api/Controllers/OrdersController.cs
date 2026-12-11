using Microsoft.AspNetCore.Mvc;
using WebProg.Api.Data;
using WebProg.Api.Models;

namespace WebProg.Api.Controllers;

[ApiController]
[Route("api/orders")]
public sealed class OrdersController(OrderRepository repository) : ControllerBase
{
    [HttpPost]
    public ActionResult<object> Create(CreateOrderRequest request)
    {
        try
        {
            var orderId = repository.Create(request);
            return Created("/api/orders", new { id = orderId });
        }
        catch (ProductUnavailableException exception)
        {
            return BadRequest(new
            {
                error = exception.Message,
                productId = exception.ProductId
            });
        }
    }
}
