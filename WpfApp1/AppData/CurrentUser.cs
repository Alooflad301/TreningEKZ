using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp1.AppData
{
    internal class CurrentUser
    {
        public static users User;
        public static bool IsAdmin => User?.roles?.role_id == 1;
    }
}
