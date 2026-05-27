using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetManagerApp.Models
{
    public class Member
    {
        public int MemberId { get; set; }
        public string RealName { get; set; }
        public string Phone { get; set; }
        public decimal Balance { get; set; } // decimal 类型专门用来存钱，精度最高
        public DateTime RegisterTime { get; set; }
    }
}
