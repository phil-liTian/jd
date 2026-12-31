using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum
{
    /// <summary>
    ///客户端消息类型
    /// </summary>
    public enum ClientMessageType
    {
        #region 订单相关 1~50
        /// <summary>
        /// 自提订单备货提醒
        /// </summary>
        [Description("自提订单备货提醒")]
        PickUpOrder = 1,
        /// <summary>
        /// 订单受理
        /// </summary>
        [Description("订单受理")]
        OrderAccept = 10,
        /// <summary>
        /// 订单发货
        /// </summary>
        [Description("订单发货")]
        OrderDelivery = 11,
        /// <summary>
        /// 售后审核
        /// </summary>
        [Description("售后审核")]
        AfterSaleApprove = 12,
        /// <summary>
        /// 退款审核
        /// </summary>
        [Description("退款审核")]
        RefundApprove = 13,

        /// <summary>
        /// 提货开始提醒
        /// </summary>
        [Description("提货开始提醒")]
        PickUpRemind =14,

        /// <summary>
        /// 未支付提醒
        /// </summary>
        [Description("未支付提醒")]
        OrderUnPayRemind = 15,

        /// <summary>
        /// 商品即将开售通知
        /// </summary>
        [Description("商品即将开售通知")]
        ProductOnSale=16,

        /// <summary>
        /// 自提到期提醒
        /// </summary>
        [Description("自提到期提醒")]
        PickUpExpire =17,



        #endregion

     
        #region 拼团相关 51~70
        /// <summary>
        /// 拼团成功
        /// </summary>
        GroupSuccess = 51,
        /// <summary>
        /// 拼团失败
        /// </summary>
        GroupFail = 52,

        #endregion


        #region 酉无忌定制  100~120
        /// <summary>
        /// 酉无忌储存成功
        /// </summary>
        DepositSuccess = 110,

        /// <summary>
        /// 酉无忌转库成功
        /// </summary>
        TransferSuccess = 120,
        #endregion
    }
}
