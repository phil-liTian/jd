using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Enum.DYC
{
    /// <summary>
    /// 模块
    /// </summary>
    public enum Module
    {
        /// <summary>
        /// 活动
        /// </summary>
        [Description("活动")]
        Activity =1,
        /// <summary>
        /// 课件
        /// </summary>
        [Description("课件")]
        Course = 2,
        /// <summary>
        /// 礼品
        /// </summary>
        [Description("礼品")]
        Gift = 3,
    }

    public enum DisplayMode
    {
        /// <summary>
        ///模式一
        /// </summary>
        [Description("模式一")]
        one =1,
        /// <summary>
        ///模式二
        /// </summary>
        [Description("模式二")]
        two =2,
        /// <summary>
        ///模式三
        /// </summary>
        [Description("模式三")]
        three = 3,
        /// <summary>
        ///模式四
        /// </summary>
        [Description("模式四")]
        four = 4
    }
}
