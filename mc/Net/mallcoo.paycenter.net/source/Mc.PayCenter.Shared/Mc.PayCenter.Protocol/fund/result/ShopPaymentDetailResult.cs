using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Protocol
{
    /// <summary>
    /// 商户收款详情
    /// </summary>
    public class ShopPaymentDetailResult
    {
        /// <summary>
        /// 应收金额
        /// </summary>
        public decimal ReceivableAmount { get; set; }

        /// <summary>
        /// 冻结资金
        /// </summary>
        public decimal FreezeAmount { get; set; }

        /// <summary>
        /// 手续费支出
        /// </summary>
        public decimal ChargeFeeExpense { get; set; }
        /// <summary>
        ///实收金额
        /// </summary>
        public decimal ActualCollectedAmount { get; set; }
        /// <summary>
        /// 支付订单表应收金额
        /// </summary>
        public decimal PayReceivableAmount { get; set; }
    }

}
