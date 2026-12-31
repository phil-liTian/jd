using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;

namespace Mc.Custom.Enum
{
    public enum Module
    {
        /// <summary>
        /// 运动云
        /// </summary>
        [Description("运动云")]
        YDYun = 1,

        [Description("静安大悦城小程序")]
        JADYC_XCX=2,

        /// <summary>
        /// 恒隆个人中心
        /// </summary>
        [Description("恒隆个人中心恒客")]
        HL_AssociateMembers = 3,

        [Description("恒隆个人中心会员")]
        HL_Members = 4,

        /// <summary>
        /// 会员卡等级 男女卡样列表
        /// </summary>
        [Description("会员卡等级 男卡样列表")]
        SampleCardList_Male = 5,

        [Description("会员卡等级 女卡样列表")]
        SampleCardList_Female = 6

    }

    /// <summary>
    /// 系统业务模块
    /// </summary>
    public enum BusinessModule
    {
        /// <summary>
        /// 全部
        /// </summary>
        [Description("全部")]
        All = 0,

        /// <summary>
        /// 商户
        /// </summary>
        [Description("商户")]
        Shop = 1,
        
        /// <summary>
        /// 礼品
        /// </summary>
        [Description("积分礼品")]
        Gift =2,

        /// <summary>
        /// 团购
        /// </summary>
        [Description("团购")]
        GroupPurchase = 3,

        /// <summary>
        /// 官方发布(活动)
        /// </summary>
        [Description("官方发布")]
        Activity = 4,

    }
}
