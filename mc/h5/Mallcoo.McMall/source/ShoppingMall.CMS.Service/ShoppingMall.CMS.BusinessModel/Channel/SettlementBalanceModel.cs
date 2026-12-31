using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    /// <summary>
    /// 清结算中心余额model
    /// </summary>
    public class SettlementBalanceModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商场名
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        /// 资金池余额
        /// </summary>
        public decimal Balance { get; set; }
    }
}
