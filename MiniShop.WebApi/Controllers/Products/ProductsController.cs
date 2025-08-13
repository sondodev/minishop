using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniShop.Application.Products.Commands;
using MiniShop.Application.Products.Queries;

namespace MiniShop.WebApi.Controllers.Products
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : Controller
    {
        private readonly IMediator mediator;

        public ProductsController(IMediator mediator)
        {
            this.mediator = mediator;
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> Get() => Ok(await mediator.Send(new GetProductsQuery()));

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([FromBody] CreateProductCommand cmd)
        {
            var dto = await mediator.Send(cmd);
            return CreatedAtAction(nameof(Get), new { id = dto.Id }, dto);
        }
    }
}
