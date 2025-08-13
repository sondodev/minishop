using MediatR;
using System;
using System.Collections.Generic;
using System.Diagnostics.SymbolStore;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniShop.Domain.Events
{
    public record OrderCreatedEvent(Guid OrderId): IDomainEvent, INotification;

    public interface IDomainEvent{ } // Marker interface => Easy to identify domain events in the system.
}
