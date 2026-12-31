using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Gift.MP.ContractModel.Gift.Model.Order
{
    public class DoExchangeModel
    {
        /// <summary>
        /// 订单号
        /// </summary>
        public long OrderId { get; set; }
        /// <summary>
        /// 是否立即核销
        /// </summary>
        public bool IsMPGiftUseNow { get; set; }
    }
}
