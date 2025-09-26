using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryManagement.Logistics.Exceptions
{
    public class CompleteDeliveryException: Exception
    {
        public CompleteDeliveryException()
        {
        }
        public CompleteDeliveryException(string message)
            : base(message)
        {
        }
        public CompleteDeliveryException(string message, Exception inner)
            : base(message, inner)
        {
        }
    }
}
