
using Microsoft.AspNetCore.Mvc;
using OrderQueue.Api.Messages;
using OrderQueue.Api.Services;

namespace OrderQueue.Api.Controllers;

[ApiController]
[Route("orders")]
public sealed class OrdersController(
    RabbitMqPublisher publisher) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> CreateOrder(
        OrderCreated order)
    {
        await publisher.PublishAsync(order);

        return Accepted(new
        {
            Message = "Order published successfully",
            order.OrderId
        });
    }
}
