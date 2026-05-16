using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InvariativePart.Models
{
    using System;
    using System.Collections.Generic;

    public partial class Order
    {
        public string Address
        {
            get
            {
                return $"{DeliveryPoint.MailIndex}, {DeliveryPoint.City}, {DeliveryPoint.Street}, {DeliveryPoint.House}";
            }
        }

        public string Status
        {
            get
            {
                return OrderStatus.Name;
            }
        }
    }
}
