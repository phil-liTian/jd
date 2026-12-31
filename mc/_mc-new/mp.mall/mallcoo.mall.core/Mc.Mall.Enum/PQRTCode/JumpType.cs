using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace Mc.Mall.Enum
{
    /// <summary>
    /// 跳转类型
    /// </summary>
    [Description("跳转类型")]
    public enum JumpType : int
    {
        /// <summary>
        /// 无意义的，防止某些序列化工具在序列化时报错
        /// </summary>
        [Description("无意义的，防止某些序列化工具在序列化时报错")]
        None = 0,

        /// <summary>
        /// 抽奖
        /// </summary>
        [Description("抽奖")]
        Lottery = 1,

        /// <summary>
        /// 领券页面
        /// </summary>
        [Description("领券页面")]
        GetCouponPage = 2,

        /// <summary>
        /// 积分领取页面
        /// </summary>
        [Description("积分领取页面")]
        GetPointsPage = 3,

        /// <summary>
        /// 活动
        /// </summary>
        [Description("活动")]
        Activity = 4,

        /// <summary>
        /// 优惠
        /// </summary>
        [Description("优惠")]
        Preferential = 5,

        /// <summary>
        /// 链接
        /// </summary>
        [Description("外部链接")]
        Link = 6,
    }

    /// <summary>
    /// 下载类型
    /// </summary>
    [Description("下载类型")]
    public enum PQRTDownLoadType : int
    {
        /// <summary>
        /// 无意义的，防止某些序列化工具在序列化时报错
        /// </summary>
        [Description("无意义的，防止某些序列化工具在序列化时报错")]
        None = 0,

        /// <summary>
        /// 全部下载
        /// </summary>
        [Description("全部下载")]
        All = 1,

        /// <summary>
        /// 未下载
        /// </summary>
        [Description("未下载")]
        NotDownLoad = 2,

        /// <summary>
        /// 选择区间
        /// </summary>
        [Description("选择区间")]
        SelSection = 3,


    }

}
