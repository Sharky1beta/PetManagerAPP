using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetManagerApp
{
    // 这是一个全局静态类，不需要 new，随时随地可以读取
    public static class UserSession
    {
        public static int CurrentEmployeeId { get; set; }
        public static string CurrentRealName { get; set; }
        public static string CurrentRole { get; set; }
    }
}
