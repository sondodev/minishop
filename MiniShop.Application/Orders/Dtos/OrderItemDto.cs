using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniShop.Application.Orders.Dtos
{
    public record CreateOrderItemDto(Guid ProductId, int Quantity);
}
