using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK
{
    public class ShopAccountFundBalance
    {
        /// <summary>
        /// 可用余额
        /// </summary>
        public decimal AvailableAmount { get; set; }

        /// <summary>
        /// 不可用余额
        /// </summary>
        public decimal PendingAmount { get; set; }


        /// <summary>
        /// 可出境金额
        /// </summary>
        public decimal FundOverseaAmount { get; set; }
        /// <summary>
        /// 退款期限内金额
        /// </summary>
        public decimal RefundPeriodAmount { get; set; }
    }
}
