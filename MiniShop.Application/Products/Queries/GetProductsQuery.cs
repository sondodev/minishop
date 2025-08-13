using MediatR;
using Microsoft.EntityFrameworkCore;
using MiniShop.Application.Common.Interfaces;
using MiniShop.Application.Products.Dtos;

namespace MiniShop.Application.Products.Queries
{
    public record GetProductsQuery : IRequest<List<ProductDto>>
    {
    }

    public class GetProductsQueryHandler : IRequestHandler<GetProductsQuery, List<ProductDto>> { 

        private readonly IAppDbContext _db;

        public GetProductsQueryHandler(IAppDbContext db)
        {
            _db = db;
        }

        public async Task<List<ProductDto>> Handle(GetProductsQuery request, CancellationToken cancellationToken)
        {
            var products = await _db.Products
                .AsNoTracking()
                .Where(p => p.IsActive)
                .Select(p => new ProductDto(
                    p.Id,
                    p.Name,
                    p.Price,
                    p.Stock,
                    p.IsActive))
                .ToListAsync(cancellationToken);
            return products;
        }
    }
}
