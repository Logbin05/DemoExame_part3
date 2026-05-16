using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InvariativePart.Models
{
    using System;
    using System.Collections.Generic;

    public partial class OrderStatus
    {
        public string Status
        {
            get
            {
                return Name;
            }
        }
    }
}
