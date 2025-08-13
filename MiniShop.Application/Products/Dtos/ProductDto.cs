using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniShop.Application.Products.Dtos
{
    public record ProductDto(
        Guid Id,
        string Name,
        decimal Price,
        int Stock,
        bool IsActive
    );
}
