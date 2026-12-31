using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;

namespace Mallcoo.AppStore.ClientAPI.Code
{
    /// <summary>
    /// 插件展示类型
    /// </summary>
    public enum PlugInShowType
    {

        /// <summary>
        /// 即刻生效
        /// </summary>
        [Description("不限制,即刻生效")]
        Now = 1,

        /// <summary>
        /// 在时间段内展示
        /// </summary>
        [Description("在时间段内展示")]
        Rank = 2
    }

    /// <summary>
    /// 服务单位
    /// </summary>
    public enum ServiceUnit
    {
        /// <summary>
        /// 月
        /// </summary>
        [Description("月")]
        Month = 1,

        /// <summary>
        /// 天
        /// </summary>
        [Description("天")]
        Day = 2,

        ///// <summary>
        ///// 年
        ///// </summary>
        //[Description("年")]
        //Year = 3,
    }

    public enum PlugInStatus
    {
        /// <summary>
        /// 禁用|0
        /// </summary>
        [Description("已禁用")]
        Freezed = 0,

        /// <summary>
        /// 启用|1
        /// </summary>
        [Description("已启用")]
        Normal = 1,

        /// <summary>
        /// 下架|-1
        /// </summary>
        [Description("已删除")]
        Delete = -1,

        /// <summary>
        /// 下架|-1
        /// </summary>
        [Description("已下架")]
        OffLine = -2,
    }

    public enum MallPlugInStatus
    {
        /// <summary>
        /// 已过期|0
        /// </summary>
        [Description("已过期")]
        Expired = 0,

        /// <summary>
        /// 已删除|-1
        /// </summary>
        [Description("已删除")]
        Delete = -1,

        /// <summary>
        /// 禁用|-2
        /// </summary>
        [Description("已禁用")]
        Freezed = -2,

        /// <summary>
        /// 已取消|-3
        /// </summary>
        [Description("已取消")]
        Canceled = -3,

        /// <summary>
        /// 启用|2
        /// </summary>
        [Description("已启用")]
        Normal = 2,

        /// <summary>
        /// 未开始|1
        /// </summary>
        [Description("未开始")]
        NotStarted = 1,
    }

    /// <summary>
    /// 活动体验类型
    /// </summary>
    public enum ExperienceType
    {
        /// <summary>
        /// 无|0
        /// </summary>
        [Description("无")]
        None = 0,

        /// <summary>
        /// H5|1
        /// </summary>
        [Description("H5")]
        H5 = 1,

        /// <summary>
        /// 小程序|2
        /// </summary>
        [Description("小程序")]
        Applets = 2,
    }

    /// <summary>
    /// 小程序类型
    /// </summary>
    public enum AppletType
    {
        /// <summary>
        /// 猫酷小程序
        /// </summary>
        [Description("猫酷小程序")]
        MallCooApplet = 0,

        /// <summary>
        /// 第三方小程序
        /// </summary>
        [Description("第三方小程序")]
        ThirdApplet = 1,
    }
}
