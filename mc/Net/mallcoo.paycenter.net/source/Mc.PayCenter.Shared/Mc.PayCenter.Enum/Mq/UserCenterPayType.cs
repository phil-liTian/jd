using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Enum
{
    /// <summary>
    /// 用户中心支付方式
    /// </summary>
    public enum UserCenterPayType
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
        Other = 7,
        /// <summary>
        /// QQ钱包
        /// </summary>
        [Description("QQ钱包")]
        QQPay = 8,
        /// <summary>
        /// 银联云支付
        /// </summary>
        [Description("银联云支付")]
        Unionpay = 9,
        /// <summary>
        /// 支票
        /// </summary>
        [Description("支票")]
        Check = 10,
        /// <summary>
        /// 储值卡
        /// </summary>
        [Description("储值卡")]
        StoredCard = 11,
        /// <summary>
        /// 优惠券
        /// </summary>
        [Description("优惠券")]
        Coupon = 12,
    }
}
