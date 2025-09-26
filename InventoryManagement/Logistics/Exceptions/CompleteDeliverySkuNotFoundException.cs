using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryManagement.Logistics.Exceptions
{
    public class CompleteDeliverySkuNotFoundException: Exception
    {
        public CompleteDeliverySkuNotFoundException()
        {
        }
        public CompleteDeliverySkuNotFoundException(string message)
            : base(message)
        {
        }
        public CompleteDeliverySkuNotFoundException(string message, Exception inner)
            : base(message, inner)
        {
        }
    }
}
