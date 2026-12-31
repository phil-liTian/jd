using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.Request
{
    /// <summary>
    /// 获取商品列表
    /// </summary>
    public class GetSpuListRequest : BaseRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 商品名称搜索
        /// </summary>
        public string ProductName { get; set; }

        /// <summary>
        /// 页码
        /// </summary>
        public int PageIndex { get; set; }

        /// <summary>
        /// 每页数量
        /// </summary>
        public int PageSize { get; set; }

        /// <summary>
        /// 构造
        /// </summary>
        public GetSpuListRequest()
        {
            PageIndex = 1;
            PageSize = 10;
        }
    }
}
