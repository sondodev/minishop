using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniShop.Application.Orders.Commands;
using System.Security.Claims;

namespace MiniShop.WebApi.Controllers.Orders
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : Controller
    {
        readonly IMediator mediator;

        public OrdersController(IMediator mediator)
        {
            this.mediator = mediator;
        }

        [HttpPost("create")]
        [Authorize(Roles = "Admin,User")]
        public async Task<IActionResult> Create([FromBody] CreateOrderCommand cmd)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var id = await mediator.Send(cmd with { CustomerId = userId });
            return Ok(new { orderId = id });
        }
    }
}
