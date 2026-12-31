using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    /// <summary>
    /// 产品查询类
    /// </summary>
    public class ProductChannelSearch
    {
        /// <summary>
        /// 集团ID
        /// </summary>
        public long GroupID { get; set; }


        /// <summary>
        /// 是否包含集团公共库
        /// </summary>
        public bool IncludeGroup { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        public long Id { get; set; }

        public string Name { get; set; }


        public DateTime? CreatedOn_Start { get; set; }

        public DateTime? CreatedOn_End { get; set; }

        /// <summary>
        /// 来源类型
        /// -2 :表示所有第三方渠道
        /// </summary>
        public int? SourceType { get; set; }
        /// <summary>
        /// 第几页
        /// </summary>
        public int PageIndex { get; set; }

        /// <summary>
        /// 每页大小
        /// </summary>
        public int PageSize { get; set; }
        

        public ProductChannelSearch()
        {
            this.PageSize = 10;
            PageIndex = 1;
        }
    }
}
