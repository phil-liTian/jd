using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Custom.Request
{
    /// <summary>
    /// 获取主题模板列表
    /// </summary>
    public class GetTitleTempleListRequest:PageBase
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 主题ID
        /// </summary>
        public long TitleID { get; set; }

        /// <summary>
        /// 模板名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 标签类型 1| 热门 2|上新
        /// </summary>
        public CustomTitleConfigLabelType LabelType { get; set; }
    }
}
