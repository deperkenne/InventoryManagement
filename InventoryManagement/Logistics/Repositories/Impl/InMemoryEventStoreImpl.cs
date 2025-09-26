using InventoryManagement.Logistics.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryManagement.Logistics.Repositories.Impl
{
    // USE THIS CLASS ONLY FOR INTEGRATION TESTING!
    public class InMemoryEventStoreImpl: IEventStoreRepository
    {

        private List<DomainEvent> _events = new List<DomainEvent>();// db simulation

        public async Task SaveEventAsync(DomainEvent domainEvent)
        {
            _events.Add(domainEvent);
            await Task.CompletedTask;
        }
        public Task<List<DomainEvent>> GetEventsForOrderAsync(string orderId)
        {
            var relatedEvents = _events.Where(e =>
                    e is SkuQuantityAllocated allocation && allocation.OrderId == orderId 
            ).ToList();

            return Task.FromResult(relatedEvents);
        }
        Task<List<DomainEvent>> IEventStoreRepository.GetAllEventsAsync()
        {
            return Task.FromResult(_events.ToList());
        }
        public Task<List<DomainEvent>> GetEventsForSkuAsync(string skuId)
        {
            var relatedEvents = _events.Where(e =>
                    e is SkuQuantityAllocated allocation && allocation.SkuId == skuId).ToList();

            return Task.FromResult(relatedEvents.ToList());
        }
    }
}
