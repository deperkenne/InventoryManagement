using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryManagement.Logistics.Exceptions
{
    public class OrderWithStatusNotFoundException: Exception
    {
        public OrderWithStatusNotFoundException()
        {
        }
        public OrderWithStatusNotFoundException(string message)
            : base(message)
        {
        }
        public OrderWithStatusNotFoundException(string message, Exception inner)
            : base(message, inner)
        {
        }
    }
}
