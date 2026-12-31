using Mallcoo.Lib.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    /// <summary>
    /// 获取标签活动入参
    /// </summary>
    public class GetProductLabelRequest
    {
        public long MallId { get; set; }

        public long ShopId { get; set; }

        public DateTime? StartTime { get; set; }

        public DateTime? EndTime { get; set; }

        public Status? Status { get; set; }
        /// <summary>
        /// 关联标签Id
        /// </summary>
        public long LabelId { get; set; }

        public string Keyword { get; set; }

        public int PageIndex { get; set; }

        public int PageSize { get; set; }

        public GetProductLabelRequest() {
            PageIndex = 1;
            PageSize = 10;
        }
    }
}
