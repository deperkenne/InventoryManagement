using InventoryManagement.Logistics.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryManagement.Logistics.Logics
{
    public interface IOrderCancellationService
    {
        Task CancelOrderAsync(string orderId);
        Task CreateAndSaveCancellationEventAsync(List<DomainEvent> eventsToRevert);
    }
}
