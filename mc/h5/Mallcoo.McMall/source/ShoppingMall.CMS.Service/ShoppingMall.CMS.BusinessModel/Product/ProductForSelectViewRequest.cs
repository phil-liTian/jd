using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    /// <summary>
    /// 商品spu 弹框选择数据参数
    /// </summary>
    public class ProductForSelectViewRequest
    {
        public long MallId { get; set; }
        public long ShopId { get; set; }

        public string Keyword { get; set; }
        /// <summary>
        /// 活动开始时间
        /// </summary>
        public DateTime StartTime { get; set; }

        /// <summary>
        /// 活动结束时间
        /// </summary>
        public DateTime EndTime { get; set; }

        public int PageIndex { get; set; }
        public int PageSize { get; set; }

        public ProductForSelectViewRequest() {
            PageIndex = 1;
            PageSize = 10;
        }
    }
}
