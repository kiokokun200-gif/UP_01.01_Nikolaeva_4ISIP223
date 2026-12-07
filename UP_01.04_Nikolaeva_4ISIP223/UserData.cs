using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UP_01._04_Nikolaeva_4ISIP223
{
    public static class UserData
    {
        public static User currentUser {  get; set; }
        public static bool isAdmin => currentUser?.RoleId == 1;

        public static bool isMen => currentUser?.RoleId == 2;

        public static bool isClient => currentUser == null || currentUser.RoleId == 3 ? true : false;

    }
}
