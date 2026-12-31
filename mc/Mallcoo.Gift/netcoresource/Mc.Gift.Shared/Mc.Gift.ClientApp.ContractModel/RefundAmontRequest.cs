using Mc.Gift.Enum;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Gift.ClientApp.ContractModel
{
    public  class RefundAmontRequest
    {
        public long MallID { get; set; }

        public long OrderId { get; set; }

        public int Count { get; set; }
    }

    public class RefundAmontModel {
        /// <summary>
        /// 退还积分
        /// </summary>
        public double RefundBonus { get; set; }
        /// <summary>
        /// 退还金额
        /// </summary>
        public double RefundAmount { get; set; }

        /// <summary>
        /// 支付方式
        /// </summary>
        public GiftPayType GiftPayType { get; set; }

    }
}
