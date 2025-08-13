using MediatR;
using MiniShop.Application.Common.Interfaces;
using MiniShop.Application.Products.Dtos;
using MiniShop.Domain.Entities;

namespace MiniShop.Application.Products.Commands
{
    public record CreateProductCommand(string Name, decimal Price, int Stock) : IRequest<ProductDto>;

    public class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, ProductDto>
    {
        private readonly IAppDbContext _db;

        public CreateProductCommandHandler(IAppDbContext db)
        {
            _db = db;
        }

        public async Task<ProductDto> Handle(CreateProductCommand request, CancellationToken cancellationToken)
        {
            var product = new Product
            {
                Name = request.Name,
                Price = request.Price,
                Stock = request.Stock,
            };

            _db.Products.Add(product);

            await _db.SaveChangesAsync(cancellationToken);

            return new ProductDto(
                Id: product.Id,
                Name: product.Name,
                Price: product.Price,
                Stock: product.Stock,
                IsActive: product.IsActive
                );
        }
    }
}
