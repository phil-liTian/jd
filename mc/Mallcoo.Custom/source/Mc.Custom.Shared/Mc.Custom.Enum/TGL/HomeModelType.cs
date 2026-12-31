using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;

namespace Mc.Custom.Enum.TGL
{
    public enum HomeModelType
    {

        [Description("GIF模块")]
        GIFModelType = 1,

        [Description("Gift模块")]
        GiftModelType = 2,

        [Description("物质精神")]
        GoodsListModelType = 3,

        [Description("太新鲜")]
        ArticleModelType = 4,

    }

    /// <summary>
    /// 定制组件配置 分类
    /// </summary>
    public enum ComponentsModelType
    {
        /// <summary>
        /// Tab 组件
        /// </summary>
        TabModelType = 1,

        /// <summary>
        /// 探索组件
        /// </summary>
        ExploreModelType = 2,

        /// <summary>
        /// 任务组件
        /// </summary>
        TaskModelType = 3,


    }
}
