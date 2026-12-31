using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum
{
    /// <summary>
    /// 订单状态
    /// </summary>
    public enum OrderStatus
    {
        /// <summary>
        /// 未支付|1
        /// </summary>
        [Description("未支付")]
        Unpay = 1,
        /// <summary>
        /// 已支付|2
        /// </summary>
        [Description("已支付")]
        Payed = 2,
        /// <summary>
        /// 已受理,合格订单|3
        /// </summary>
        [Description("已受理")]
        Accepted = 3,
        /// <summary>
        /// 已发货|4
        /// </summary>
        [Description("已发货")]
        Send = 4,


        ///// <summary>
        ///// 申请退款中|5
        ///// </summary>
        //[Description("申请退款中")]
        //Refunding = 5,
        ///// <summary>
        ///// 退款已审核|6
        ///// </summary>
        //[Description("退款已审核")]
        //RefundAudited = 6,
        ///// <summary>
        ///// 退款已完成|7
        ///// </summary>
        //[Description("退款已完成")]
        //Refunded = 7,

        /// <summary>
        /// 成功交易订单|8
        /// </summary>
        [Description("成功交易订单")]
        Accomplished = 8,

        ///// <summary>
        ///// 已过期|9
        ///// </summary>
        //[Description("已过期")]
        //Expired = 9,


        /// <summary>
        /// 交易关闭(管理员关闭订单)|10
        /// </summary>
        [Description("交易关闭(管理员关闭)")]
        AuditClose = 10,
        /// <summary>
        /// 退款退货中|11
        /// </summary>
        //[Description("退款退货中")]
        //Returning = 11,
        /// <summary>
        /// 交易关闭(系统自动关闭订单)|12 含用户手动取消订单
        /// </summary>
        [Description("交易关闭")]
        SystemClose = 12,
    }

    /// <summary>
    /// 第三方订单状态
    /// </summary>
    public enum ThirdPartyOrderStatus
    {
        /// <summary>
        /// 空，兼容老数据
        /// </summary>
        [Description("空")]
        None = 0,

        /// <summary>
        /// 未创建|1
        /// </summary>
        [Description("未创建")]
        UnCreated = 1,

        /// <summary>
        /// 未支付|2
        /// </summary>
        [Description("未支付")]
        UnPayed = 2,

        /// <summary>
        /// 支付成功|3
        /// </summary>
        [Description("支付成功")]
        Payed = 3,

        /// <summary>
        /// 创建失败|4
        /// </summary>
        [Description("创建失败")]
        CreateFailed = 4,

        /// <summary>
        /// 支付失败|5{}
        /// </summary>
        [Description("支付失败")]
        PayFailed = 5,

        /// <summary>
        /// 已发货|6
        /// </summary>
        [Description("已发货")]
        Send = 6,

        /// <summary>
        /// 已退货|7
        /// </summary>
        [Description("已退货")]
        Refunded = 7,

        /// <summary>
        /// 拒收|8
        /// </summary>
        [Description("拒收")]
        Refused = 8,

        /// <summary>
        /// 已退款|9
        /// </summary>
        [Description("已退款")]
        RefundedAmount = 9,

        #region 京东国际（海库）/京东全球购 专用
        /// <summary>
        /// 已支付待清关 | 20
        /// </summary>
        [Description("已支付待清关")]
        HKECM_PayNotCustomDelivery = 20,

        /// <summary>
        /// 清关申请中 | 21
        /// </summary>
        [Description("清关申请中")]
        HKECM_CustomDeliveryInt = 21,

        /// <summary>
        /// 完成 | 22
        /// </summary>
        [Description("完成")]
        HKECM_Complete = 22,

        /// <summary>
        /// 清关失败 | 23
        /// </summary>
        [Description("清关失败")]
        HKECM_CustomDeliveryFail = 23,
        #endregion

        #region 福禄/橙券 专用

        /// <summary>
        /// 充值中 | 30
        /// </summary>
        [Description("充值中")]
        Fulu_Recharging =30,

        /// <summary>
        /// 充值失败 | 31
        /// </summary>
        [Description("充值失败")]
        Fulu_RechargFail =31,

        /// <summary>
        /// 充值成功 | 32
        /// </summary>
        [Description("充值成功")]
        Fulu_RechargSuccess =32,

        #endregion
    }

    /// <summary>
    /// 京东速配订单状态
    /// 全程跟踪状态分为抢单成功、取货失败、超时未抢单、配送员收货、骑士到店、拒收、妥投
    /// </summary>
    public enum JDSendStatus
    {
        /// <summary>
        /// 未创建京东速配单|0
        /// </summary>
        [Description("未创建京东速配单")]
        None = 0,
        /// <summary>
        /// 抢单成功|1
        /// </summary>
        [Description("抢单成功")]
        Graped = 1,
        /// <summary>
        /// 取货失败|2
        /// </summary>
        [Description("取货失败")]
        PickUpFailed = 2,
        /// <summary>
        /// 超时未抢单|3
        /// </summary>
        [Description("超时未抢单")]
        TimeOut = 3,
        /// <summary>
        /// 配送员收货|4
        /// </summary>
        [Description("配送员收货")]
        PickUped = 4,

        /// <summary>
        /// 骑士到店|5
        /// </summary>
        [Description("骑士到店")]
        OnShop = 5,

        /// <summary>
        /// 拒收|6
        /// </summary>
        [Description("拒收")]
        Refused = 6,

        /// <summary>
        /// 妥投|7
        /// </summary>
        [Description("妥投")]
        Completed = 7,


        /// <summary>
        /// 已创建京东速配单|8
        /// </summary>
        [Description("已创建京东速配单")]
        Created = 8,

        /// <summary>
        /// 京东速配下单失败|9
        /// </summary>
        [Description("京东速配下单失败")]
        CreateFail = 9,

        /// <summary>
        /// 京东速配已取消
        /// </summary>
        [Description("京东速配已取消")]
        Canceled = 10,
    }

}
