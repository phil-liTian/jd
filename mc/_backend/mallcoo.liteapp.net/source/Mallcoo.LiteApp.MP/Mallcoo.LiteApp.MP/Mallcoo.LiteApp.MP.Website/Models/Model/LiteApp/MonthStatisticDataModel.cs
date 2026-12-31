using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mallcoo.LiteApp.MP.Models
{
    public class MonthStatisticDataModel
    {
       public int MonthAuditTimes { get; set; }
        public int MonthRestAuditTimes { get; set; }
        public int MonthSpeedupAuditTimes { get; set; }
        public int MonthRestSpeedupAuditTimes { get; set; }
    }
}