using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace Mc.AppStore.ClientApp.Enum
{
    /// <summary>
    /// 定价方式
    /// </summary>
    public enum AppStorePricingPattern
    {
        /// <summary>
        /// 空
        /// </summary>
        [Description("空")]
        None = 0,

        /// <summary>
        /// 按年
        /// </summary>
        [Description("按年")]
        Year =1,

        /// <summary>
        /// 按次
        /// </summary>
        [Description("按次")]
        Frequency =2,

        /// <summary>
        /// 面议
        /// </summary>
        [Description("面议")]
        Interview=3

    }
}
