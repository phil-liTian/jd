using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace Mc.ClientUser.Enum
{
    /// <summary>
    /// 支付方式
    /// </summary>
    public enum PayType
    {
        /// <summary>
        /// 现金
        /// </summary>
        [Description("现金")]
        Cash = 1,
        /// <summary>
        ///支付宝
        /// </summary>
        [Description("支付宝")]
        AliPay = 2,
        /// <summary>
        /// 微信
        /// </summary>
        [Description("微信")]
        WeiXin = 3,
        /// <summary>
        /// 银行卡
        /// </summary>
        [Description("银行卡")]
        BankCard = 4,
        /// <summary>
        /// 平安付
        /// </summary>
        [Description("平安付")]
        PaPay = 5,
        /// <summary>
        /// 点评
        /// </summary>
        [Description("点评")]
        MeiTuan = 6,

        /// <summary>
        /// 其他
        /// </summary>
        [Description("其他")]
        Other=7,
        /// <summary>
        /// QQ钱包
        /// </summary>
        [Description("QQ钱包")]
        QQPay =8,
        /// <summary>
        /// 银联云支付
        /// </summary>
        [Description("银联云支付")]
        Unionpay =9,
        /// <summary>
        /// 支票
        /// </summary>
        [Description("支票")]
        Check =10,
        /// <summary>
        /// 储值卡
        /// </summary>
        [Description("储值卡")]
        StoredCard =11,
        /// <summary>
        /// 优惠券
        /// </summary>
        [Description("优惠券")]
        Coupon =12,
        /// <summary>
        /// 白条
        /// </summary>
        [Description("白条")]
        BaiTiao=13,
        /// <summary>
        /// 云闪付支付
        /// </summary>
        [Description("云闪付支付")]
        Yunshanfu = 14,

        /// <summary>
        /// 数字人民币
        /// </summary>
        [Description("数字人民币")]
        DCEP = 15,

        /// <summary>
        /// Visa卡
        /// </summary>
        [Description("Visa卡")]
        Visa = 16,

        /// <summary>
        /// 万事达卡
        /// </summary>
        [Description("万事达卡")]
        Master = 17,

        /// <summary>
        /// 运通卡
        /// </summary>
        [Description("运通卡")]
        Ammer = 18,

        /// <summary>
        /// 抖音
        /// </summary>
        [Description("抖音")]
        Douyin = 20

    }
}
