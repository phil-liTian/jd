using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity
{
    public class GiftResult
    {
        public int c { get; set; }
        public int m { get; set; }
        public GiftInfo[] d { get; set; }
        public object e { get; set; }
    }

    public class GiftInfo
    {
        public long id { get; set; }
        public string n { get; set; }
        public string p { get; set; }
        public float b { get; set; }
        public int sc { get; set; }
        public int ec { get; set; }
        public int rc { get; set; }
        public int mcc { get; set; }
        public bool iht { get; set; }
        public string tn { get; set; }
        public int OrderRank { get; set; }
        public int GiftCategoryID { get; set; }
        public int CurrencyType { get; set; }
        public float CurrencyValue { get; set; }
        public string OnlineTime { get; set; }
        public string OfflineTime { get; set; }
        
    }

}
