using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum.Custom
{
    /// <summary>
    /// 定制活动配置类型
    /// </summary>
    public enum CustomConfigType
    {
        /// <summary>
        /// 酒体页面配置
        /// </summary>
        [Description("酒体页面配置")]
        WineBody=1,

        /// <summary>
        /// 风味页面配置
        /// </summary>
        [Description("风味页面配置")]
        Relish =2,

        /// <summary>
        /// 定制酒标
        /// </summary>
        [Description("定制酒标")]
        WineLabel = 3,

        /// <summary>
        /// 定制酒标背景
        /// </summary>
        [Description("定制酒标背景")]
        WineLabelBack = 4,

        /// <summary>
        /// 定制寄语
        /// </summary>
        [Description("定制文字")]
        Wishes=5,

    }
}
