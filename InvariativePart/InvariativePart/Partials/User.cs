using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InvariativePart.Models
{
    using System;
    using System.Collections.Generic;

    public partial class User
    {
        // Метод для вывода полного имени пользователя.
        public string FullName
        {
            get
            {
                return $"{FName} {LName} {MName}";
            }
        }
    }
}
