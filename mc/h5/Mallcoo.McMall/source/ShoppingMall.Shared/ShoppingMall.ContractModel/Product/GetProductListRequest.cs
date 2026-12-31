using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel
{

    /// <summary>
    /// 获取商品列表接口入参
    /// </summary>
    public class GetProductListRequest
    {
        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// 商品分类Id
        /// </summary>
        public long CategoryId { get; set; }

        /// <summary>
        /// 当前页码
        /// </summary>
        public int PageIndex { get; set; }

        /// <summary>
        /// 每页数量 默认20条 最多100条
        /// </summary>
        public int PageSize { get; set; }

        public GetProductListRequest()
        {
            PageIndex = 1;
            PageSize = 20;
        }
    }
}
