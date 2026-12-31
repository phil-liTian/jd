using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    /// <summary>
    /// 商品选择弹框请求参数
    /// </summary>
    public class GetSkuForSelectRequest
    {
        public long MallId { get; set; }
        public long ShopId { get; set; }
        public string Keyword { get; set; }

        public bool IsSupportCoupon { get; set; }

        public List<long> ShopIdList { get; set; }

        /// <summary>
        /// 是否包含公共库商品
        /// </summary>
        public bool IncludePCL { get; set; }

        /// <summary>
        /// 是否支持集团公共库
        /// </summary>
        public bool IncludeGroupPCL { get; set; }

        public int PageIndex { get; set; }
        public int PageSize { get; set; }

        public GetSkuForSelectRequest()
        {
            PageIndex = 1;
            PageSize = 10;
            IsSupportCoupon = true;
        }
    }
}
