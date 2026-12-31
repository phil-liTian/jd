using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Mc.Park.Enum
{
    /// <summary>
    /// 停车场订单-权益使用
    /// </summary>
    public enum RightType
    {
        /// <summary>
        /// 第三方优惠
        /// </summary>
        ThirdPrivilege = 1,

        /// <summary>
        /// 商场补贴
        /// </summary>
        MallSubsidy = 2,

        /// <summary>
        /// 会员权益
        /// </summary>
        MembershipRights = 3,

        /// <summary>
        /// 停车券
        /// </summary>
        ParkingCoupon = 4,

        /// <summary>
        /// 积分
        /// </summary>
        Points = 5

    }

    /// <summary>
    /// 这里是车场订单页面用到的支付方式，如果添加支付方式筛选，需要在搜索的地方（ParkFeeOrderRepo）针对payType添加分支
    /// </summary>
    public enum PayTypeMapping
    {
        /// <summary>
        /// 支付宝
        /// </summary>
        [Description("支付宝")]
        AliPay = 1,
        /// <summary>
        /// 微信
        /// </summary>
        [Description("微信")]
        WeixinPay,
        /// <summary>
        /// 银联全渠道 
        /// </summary>
        [Description("银联全渠道")]
        UnionPayAllWay,
        /// <summary>
        /// 现金
        /// </summary>
        [Description("现金")]
        Cash,
        /// <summary>
        /// 平安付
        /// </summary>
        [Description("平安付")]
        PaPay,
        /// <summary>
        /// 威富通
        /// </summary>
        [Description("威富通")]
        WftWx,
        /// <summary>
        /// 银联商务
        /// </summary>
        [Description("银联商务")]
        UmsWxPay,
        /// <summary>
        /// 无
        /// </summary>
        [Description("无")]
        No,
        /// <summary>
        /// 招行一网通
        /// </summary>
        [Description("招行一网通")]
        CmbPay,
        /// <summary>
        /// 京东白条
        /// </summary>
        [Description("京东白条")]
        JdPay,
        /// <summary>
        /// 云闪付
        /// </summary>
        [Description("云闪付")]
        YunShanFu,
        /// <summary>
        /// 工行
        /// </summary>
        [Description("工行")]
        ICBC,
        /// <summary>
        /// 客服台缴费
        /// </summary>
        [Description("客服台缴费")]
        CustomerPayment
    }
}
