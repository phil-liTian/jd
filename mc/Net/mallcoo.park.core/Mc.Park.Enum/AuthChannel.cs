using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Mc.Park.Enum
{
    /// <summary>
    /// 授权渠道
    /// </summary>
    public enum AuthChannel
    {
        /// <summary>
        /// 无
        /// </summary>
        [Description("无")]
        NoChannel = 0,

        /// <summary>
        /// 支付宝
        /// </summary>
        [Description("支付宝")]
        AliPay = 1,

        /// <summary>
        /// 微信无感
        /// </summary>
        [Description("微信无感")]
        WeiXinPay = 2,

        /// <summary>
        /// 权益抵扣
        /// </summary>
        [Description("权益停车")]
        RightsPay = 3,

        /// <summary>
        /// 银联
        /// </summary>
        [Description("银联")]
        ChinaUnionPay = 5,

        /// <summary>
        /// 招行
        /// </summary>
        [Description("招行")]
        CMB = 4,

        /// <summary>
        ///京东免密
        /// </summary>
        [Description("白条无感支付")]
        JDPAY = 6,

        /// <summary>
        ///微信支付分停车
        /// </summary>
        [Description("微信支付分停车")]
        WXPayPointPark = 7,


    }
}
