using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Api.Request
{
    public class MallProductRequest
    {
        public long MallID { get; set; }
        /// <summary>
        /// 商品名称/商品编号
        /// </summary>
        public string Keyword { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }
        /// <summary>
        /// 商品库Id
        /// </summary>
        public long ProductChannelId { get; set; }

        public int PageIndex { get; set; }

        public int PageSize { get; set; }
    }
}
