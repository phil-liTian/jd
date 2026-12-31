using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.ViewModel
{
   public class SearchReturnBonusHistoryViewModel
    {
        public long MallID { get; set; }

        public string TradeStartTime { get; set; }

        public string TradeEndTime { get; set; }

        public string ReturnBonusStartTime { get; set; }

        public string ReturnBonusEndTime { get; set; }

        public string Mobile { get; set; }

        public string CardNo { get; set; }

        public string TradeSerialNo { get; set; }

        public string ShopName { get; set; }
    }
}
