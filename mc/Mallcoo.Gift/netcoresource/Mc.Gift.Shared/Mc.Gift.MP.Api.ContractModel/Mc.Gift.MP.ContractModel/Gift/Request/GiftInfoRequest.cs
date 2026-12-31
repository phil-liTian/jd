using Mc.Gift.Enum;
using Mc.Gift.MP.ContractModel.Base;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Gift.MP.ContractModel.Gift.Request
{
    public  class GiftInfoRequest:BaseIDRequest
    {
        /// <summary>
        /// 支付方式
        /// </summary>
        public GiftPayType PayType { get; set; } = GiftPayType.BonusPayment;
        /// <summary>
        /// 物流方式
        /// </summary>
        public ExpressType ExpressType { get; set; } = ExpressType.SelfPickUp;
        /// <summary>
        /// 是否复制
        /// </summary>
        public bool IsCopy { get; set; } = false;
    }
}
