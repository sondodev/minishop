using MediatR;
using Microsoft.EntityFrameworkCore;
using MiniShop.Application.Common.Interfaces;
using MiniShop.Domain.Events;

namespace MiniShop.Application.Orders.Events
{
    public class OrderCreatedEventHandler : INotificationHandler<OrderCreatedEvent>
    {
        private readonly IAppDbContext _db;

        public OrderCreatedEventHandler(IAppDbContext db)
        {
            _db = db;
        }

        public async Task Handle(OrderCreatedEvent notification, CancellationToken cancellationToken)
        {
            var order = await _db.Orders.FirstOrDefaultAsync(o => o.Id == notification.OrderId);

            if (order == null)
            {
                throw new InvalidOperationException($"Order with ID {notification.OrderId} not found.");
            }

            var orderItems = order.Items.Select(item => item.ProductId).ToList();
            var productToUpdate = await _db.Products
                .Where(p => orderItems.Contains(p.Id))
                .ToListAsync(cancellationToken);

            foreach (var item in order.Items)
            {
                var product = productToUpdate.FirstOrDefault(p => p.Id == item.ProductId);
                if (product != null)
                {
                    product.Stock -= item.Quantity;
                    if (product.Stock < 0)
                    {
                        throw new InvalidOperationException($"Insufficient stock for product {product.Name}.");
                    }
                }
            }

            await _db.SaveChangesAsync(cancellationToken);
        }
    }
}
