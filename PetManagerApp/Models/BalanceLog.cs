using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetManagerApp.Models
{
    public class BalanceLog
    {
        public int LogId { get; set; }
        public int MemberId { get; set; }
        public decimal Amount { get; set; }
        public string LogType { get; set; }
        public string Remark { get; set; }
        public DateTime CreateTime { get; set; }
    }
}
