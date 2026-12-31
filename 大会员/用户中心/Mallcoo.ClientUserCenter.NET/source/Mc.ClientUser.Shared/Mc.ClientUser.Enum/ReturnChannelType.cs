using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using System.ComponentModel;

namespace Mc.ClientUser.Enum
{
    public enum ReturnChannelType
    {
        /// <summary>
        /// 后台
        /// </summary>
        [Description("后台")]
        Backstage=1,
        /// <summary>
        /// 开放接口
        /// </summary>
        [Description("开放接口")]
        OpenInterface=2,
        /// <summary>
        /// 支付宝口碑
        /// </summary>
        [Description("支付宝口碑")]
        AliPay=3,
        /// <summary>
        /// 积分商城
        /// </summary>
        [Description("积分商城")]
        BonusMall =4,
        /// <summary>
        /// 天猫云Mall
        /// </summary>
        [Description("天猫云Mall")]
        TMallCloudMall = 5,
        /// <summary>
        /// 微信商圈
        /// </summary>
        [Description("微信商圈")]
        WeiXinMall = 6,
        /// <summary>
        /// 买单
        /// </summary>
        [Description("买单")]
        PayBill = 7,
        /// <summary>
        /// 云闪付商圈
        /// </summary>
        [Description("云闪付商圈")]
        Yunshanfu = 8,

        /// <summary>
        /// 美团支付即积分
        /// </summary>
        [Description("美团支付即积分")]
        MeiTuanByMT = 16,

        /// <summary>
        /// 点评支付即积分
        /// </summary>
        [Description("点评支付即积分")]
        MeiTuanByDP = 17,

        /// <summary>
        /// 抖音团单
        /// </summary>
        [Description("抖音团单")]
        DouYinTuan = 20,

        /// <summary>
        /// 抖音来客
        /// </summary>
        [Description("抖音来客")]
        DouYinLaiKe = 21,
    }
}
