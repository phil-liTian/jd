using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum.Custom
{
    /// <summary>
    /// 分销订单记录表 Activity
    /// </summary>
    public enum DrpOrderActionType
    {
        #region 分销订单
        /// <summary>
        /// 分销订单创建
        /// </summary>
        DrpCreated = 3010,

        /// <summary>
        /// 分销订单取消
        /// </summary>
        DrpCancel = 3030,

        /// <summary>
        /// 分销订单支付
        /// </summary>
        DrpPaid = 3050,

        /// <summary>
        /// 分销订单分账
        /// </summary>
        DrpSubAmount = 3070,

        /// <summary>
        /// 分销佣金解冻
        /// </summary>
        DrpThaw = 3080,

        /// <summary>
        /// 分销订单全部退款
        /// </summary>
        DrpAllRefund = 3090,
        #endregion

        #region 自用提货
        /// <summary>
        /// 自提订单创建
        /// </summary>
        SelfBuyCreated = 4010,

        /// <summary>
        /// 自提订单取消
        /// </summary>
        SelfBuyCancel = 4030,

        /// <summary>
        /// 自提订单支付
        /// </summary>
        SelfBuyPaid = 4050,

        /// <summary>
        /// 自提订单分账
        /// </summary>
        SelfBuySubAmount = 4070,

        /// <summary>
        /// 自提佣金解冻
        /// </summary>
        SelfBuyThaw = 4080,

        /// <summary>
        /// 自提订单全部退款
        /// </summary>
        SelfBuyAllRefund = 4090,
        #endregion





    }
}
