using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum.Custom
{
    /// <summary>
    /// 标签类型 1| 热门 2|上新
    /// </summary>
    public enum CustomTitleConfigLabelType
    {

        /// <summary>
        /// 热门
        /// </summary>
        [Description("热门")]
        Host = 1,

        /// <summary>
        /// 上新
        /// </summary>
        [Description("上新")]
        New = 2,
    }
}
