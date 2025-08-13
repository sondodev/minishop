using MediatR;
using Microsoft.EntityFrameworkCore;
using MiniShop.Application.Common.Interfaces;
using MiniShop.Application.Orders.Dtos;
using MiniShop.Domain.Entities;
using MiniShop.Domain.Events;

namespace MiniShop.Application.Orders.Commands
{
    public record CreateOrderCommand(string CustomerId, List<CreateOrderItemDto> Items) : IRequest<Guid>;

    public class CreateOrderCommandHandler : IRequestHandler<CreateOrderCommand, Guid>
    {
        private readonly IAppDbContext _db;
        private IPublisher _publisher;

        public CreateOrderCommandHandler(IAppDbContext db, IPublisher publisher)
        {
            _db = db;
            _publisher = publisher;
        }

        public async Task<Guid> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
        {
            // Load products to check stock
            var products = await _db.Products
                .Where(p => request.Items.Select(i => i.ProductId).Contains(p.Id))
                .ToListAsync(cancellationToken);

            // Validate stock for each item in the order
            foreach (var item in request.Items)
            {
                var product = products.FirstOrDefault(p => p.Id == item.ProductId);
                if (product == null)
                {
                    throw new InvalidOperationException($"Product {item.ProductId} is not available.");
                }
                if (product.Stock < item.Quantity)
                {
                    throw new InvalidOperationException($"Product {item.ProductId} is insufficient stock.");
                }
            }

            // Create order
            var order = new Order
            {
                CustomerId = request.CustomerId,
                Items = request.Items.Select(i => new OrderItem
                {
                    ProductId = i.ProductId,
                    ProductName = products.First(p => p.Id == i.ProductId).Name,
                    Price = products.First(p => p.Id == i.ProductId).Price,
                    Quantity = i.Quantity
                }).ToList()
            };

            _db.Orders.Add(order);
            await _db.SaveChangesAsync(cancellationToken);

            // Publish domain event
            try
            {
                await _publisher.Publish(new OrderCreatedEvent(order.Id), cancellationToken);
            }
            catch
            {
                throw;
            }

            return order.Id;
        }
    }
}
