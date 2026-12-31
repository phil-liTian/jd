using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Custom.Request
{
    /// <summary>
    /// 获取主题列表
    /// </summary>
    public class GetCustomTitleRequest:PageBase
    {

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 主题名称
        /// </summary>
        public string Title { get; set; }


        /// <summary>
        /// 标签类型 1| 热门 2|上新
        /// </summary>
        public CustomTitleConfigLabelType LabelType { get; set; }

        /// <summary>
        /// 状态 1 草稿 10 下架 20 上架
        /// </summary>
        public CustomTitleConfigStatus ConfigStatus { get; set; }
    }
}
