using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum
{
    /// <summary>
    /// 内部支付方式
    /// </summary>
    public enum OwnPayType : int
    {
        /// <summary>
        /// 支付宝（包含所有支付宝支付方式 | 1）
        /// </summary>
        [Description("支付宝")]
        AliPay = 1,

        /// <summary>
        /// 微信（包含所有微信支付方式 | 2）
        /// </summary>
        [Description("微信")]
        WeChatPay = 2,

        /// <summary>
        /// 银联全渠道 | 3
        /// </summary>
        [Description("银联全渠道")]
        UnionPayAllWay = 3,

        /// <summary>
        /// 平安付 | 4
        /// </summary>
        [Description("平安付")]
        PaPay = 4,

        /// <summary>
        /// 会员积分 | 5
        /// </summary>
        [Description("会员积分")]
        MemberPoint = 5,

        /// <summary>
        /// 钱+积分混合 | 6
        /// </summary>
        [Description("钱+积分混合")]
        MoneyAndPoint = 6,

        /// <summary>
        /// 微信电商收付通
        /// </summary>
        [Description("微信电商收付通")]
        WxPayNew = 7,

        /// <summary>
        /// 储值卡 | 8 星河提货卡
        /// </summary>
        [Description("星河提货卡")]
        XinHeValueCard = 8,

        /// <summary>
        /// 抖音支付 | 9 抖音支付
        /// </summary>
        [Description("抖音支付")]
        TiktokPay = 9,

        /// <summary>
        /// 卓悦汇小程序钱包支付 | 10 卓悦汇小程序钱包支付
        /// </summary>
        [Description("卓悦汇小程序钱包支付")]
        Injoyminwallet = 10,

    }
}
