using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum
{
    /// <summary>
    /// 第三方接口类型
    /// </summary>
    public enum ThirdApiType
    {
        /// <summary>
        /// 享库存接口
        /// </summary>
        [Description("享库存")]
        XKCUN = 50,

        /// <summary>
        /// 猫库勋章接口
        /// </summary>
        [Description("猫库勋章")]
        McMedal = 60,


        /// <summary>
        /// JCQ消息接口
        /// </summary>
        [Description("JCQ消息")]
        JCQ = 70,

        /// <summary>
        /// 京东开普勒接口
        /// </summary>
        [Description("京东开普勒接口")]
        JDCPT = 80,

        /// <summary>
        /// 京东全球购接口
        /// </summary>
        [Description("京东全球购接口")]
        JDWorldwide = 81,


        /// <summary>
        /// 电商ERP
        /// </summary>
        [Description("电商ERP")]
        ShoppingERP = 90,

        /// <summary>
        ///顺丰接口
        /// </summary>
        [Description("顺丰接口")]
        SFApi = 200,


        /// <summary>
        /// 电商分销
        /// </summary>
        [Description("电商分销")]
        ShoppingDistribute = 100,

        /// <summary>
        /// 酉无忌京东快递
        /// </summary>
        [Description("酉无忌京东快递")]
        YOSJD = 300,

        /// <summary>
        /// 京东VOP | 400
        /// </summary>
        [Description("京东VOP")]
        JDVOP = 400,

        /// <summary>
        /// 京东国际 | 500
        /// </summary>
        [Description("京东国际")]
        JDInternational = 500,

        /// <summary>
        /// 企业微信 | 600
        /// </summary>
        [Description("企业微信")]
        EnterpriseWX =600,

        /// <summary>
        /// 顺丰_吉首
        /// </summary>
        [Description("顺丰_吉首")]
        SF_JiShou =1001,

        /// <summary>
        /// 顺丰_吉首
        /// </summary>
        [Description("顺丰_长沙")]
        SF_ChangSha =1010,

        /// <summary>
        /// aigc
        /// </summary>
        [Description("aigc")]
        Aigc =1020,

        /// <summary>
        /// 智能会话
        /// </summary>
        [Description("智能会话")]
        AigcChat=1030,

        /// <summary>
        /// 京东融合收银台
        /// </summary>
        [Description("京东融合收银台")]
        JDMiniPay=1100,

        /// <summary>
        /// 京东POP店
        /// </summary>
        [Description("京东POP店")]
        JDPOP=1200,

        /// <summary>
        /// 通联储值卡
        /// </summary>
        [Description("通联储值卡")]
        AllinPay = 1300,

        /// <summary>
        /// op服务
        /// </summary>
        [Description("OP服务")]
        OPService=1400,

        /// <summary>
        /// 抖店
        /// </summary>
        [Description("抖店")]
        DouDian = 1500,

        /// <summary>
        /// 微信小程序物流助手
        /// </summary>
        [Description("微信小程序物流助手")]
        WxMiniExpress=2000,

        /// <summary>
        /// 西瓜券
        /// </summary>
        [Description("西瓜券")]
        XiGuaCoupon =3000,

        /// <summary>
        /// 抖音小程序
        /// </summary>
        [Description("抖音小程序")]
        TiktokApplet= 1600,

        /// <summary>
        /// 猫酷OpenService
        /// </summary>
        [Description("猫酷OpenService")]
        McOpenService= 1700,

        /// <summary>
        /// 福禄
        /// </summary>
        [Description("福禄")]
        FuLu =3100,

        /// <summary>
        /// 橙券
        /// </summary>
        [Description("橙券")]
        ChengQuan=3500,

        /// <summary>
        /// 京东菁选
        /// </summary>
        [Description("京东菁选")]
        JDJingXuan=3600,
    }
}
