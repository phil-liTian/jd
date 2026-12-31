using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum.Custom
{
    /// <summary>
    /// 定制主题状态 1 草稿 10 下架 20 上架
    /// </summary>
    public enum CustomTitleConfigStatus
    {
        /// <summary>
        /// 草稿
        /// </summary>
        [Description("草稿")]
        Draft = 1,

        /// <summary>
        /// 下架
        /// </summary>
        [Description("下架")]
        OffLine = 10,

        /// <summary>
        /// 上架
        /// </summary>
        [Description("上架")]
        OnLine = 20,
    }
}
