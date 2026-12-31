using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace Mc.ClientUser.Enum
{
    public enum ConsBonusOrigin
    {
        /// <summary>
        /// posbox
        /// </summary>
        [Description("posbox")]
        PosBox = 1,
        /// <summary>
        /// 扫码积分
        /// </summary>
        [Description("扫码积分")]
        BigPos = 2,
        /// <summary>
        /// 客服台积分
        /// </summary>
        [Description("客服台积分")]
        CRMRecord = 3,
        /// <summary>
        /// 拍照积分
        /// </summary>
        [Description("拍照积分")]
        PhotoBonus = 4,
        /// <summary>
        /// pos机
        /// </summary>
        [Description("pos机")]
        Pos = 5,
        /// <summary>
        /// 线下CRM
        /// </summary>
        [Description("线下CRM")]
        CRM = 6,
        /// <summary>
        /// 暂时只对接了口碑
        /// </summary>
        [Description("口碑")]
        AliPay = 7,
        /// <summary>
        /// 平安付
        /// </summary>
        [Description("平安付")]
        PaPay = 8,
        /// <summary>
        /// 点评
        /// </summary>
        [Description("点评")]
        MeiTuan = 9,
        /// <summary>
        /// 天猫云Mall
        /// </summary>
        [Description("天猫云Mall")]
        TMallCloudMall = 10,
        /// <summary>
        /// 微信商圈
        /// </summary>
        [Description("微信商圈")]
        WeiXinMall = 11,
        /// <summary>
        /// 积分商城
        /// </summary>
        [Description("积分商城")]
        BonusMall = 12,
        /// <summary>
        /// 买单
        /// </summary>
        [Description("买单")]
        PayBill=13,
        /// <summary>
        /// 云闪付商圈
        /// </summary>
        [Description("云闪付商圈")]
        Yunshanfu = 14,
        /// <summary>
        /// AI识别拍照积分
        /// </summary>
        [Description("AI识别拍照积分")]
        AIPhotoBonus = 15,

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
        /// 美团支付即积分(团单)
        /// </summary>
        [Description("美团支付即积分(团单)")]
        MTSHOP = 18,

        /// <summary>
        /// 点评支付即积分(团单)
        /// </summary>
        [Description("点评支付即积分(团单)")]
        DPSHOP = 19,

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
