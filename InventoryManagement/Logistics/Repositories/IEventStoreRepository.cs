using InventoryManagement.Logistics.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryManagement.Logistics.Repositories
{
    public interface IEventStoreRepository
    {
        Task SaveEventAsync(DomainEvent domainEvent);
        Task<List<DomainEvent>> GetAllEventsAsync();
        Task<List<DomainEvent>> GetEventsForOrderAsync(string orderId);
        Task<List<DomainEvent>> GetEventsForSkuAsync(string skuId);
    }
}
