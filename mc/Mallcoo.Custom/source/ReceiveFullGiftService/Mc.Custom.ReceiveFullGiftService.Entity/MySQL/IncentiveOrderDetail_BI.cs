using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ReceiveFullGiftService.Entity.MySQL
{
    public class IncentiveOrderDetail_BI
    {
        public string DetailID { get; set; }
        public long MallID { get; set; }
        /// <summary>
        /// 参与记录对应满赠活动id（"IBRID"）
        /// </summary>
        public long IBRID { get; set; }
        /// <summary>
        /// 参与记录对应子规则id （"IARID"）
        /// </summary>
        public long IARID { get; set; }
        /// <summary>
        /// 参与记录对应子规则名称（ "IARName"）
        /// </summary>
        public string IARName { get; set; }
        public long ShopID { get; set; }
        public string ShopName { get; set; }
        public string Area { get; set; }
        public double Money { get; set; }
        public DateTime TradeTime { get; set; }
    }
}
