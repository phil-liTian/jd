using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;

namespace Mc.Gift.Enum
{
    /// <summary>
    /// 订单支付方式
    /// </summary>
    public enum GiftPayType
    {

        /// <summary>
        /// 全积分支付
        /// </summary>
        [Description("全积分支付")]
        BonusPayment = 0,

        /// <summary>
        /// 混合支付
        /// </summary>
        [Description("混合支付")]
        MixedPayment = 1
    }
}
