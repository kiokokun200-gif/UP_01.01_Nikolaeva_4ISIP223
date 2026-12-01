using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UP_01._04_Nikolaeva_4ISIP223
{
    public partial class User
    {
        public string FIO => $"{LastName} {FirstName} {MiddleName}";

    }
}
