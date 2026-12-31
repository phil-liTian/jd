using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.ThirdPlatform.Request
{
    /// <summary>
    /// 第三方平台获取获取商品列表
    /// </summary>
    public class ProductListForCQRequest : BaseForVirtualRequest
    {

        /// <summary>
        /// 主商品编码
        /// </summary>
        public long SpuID { get; set; }

        /// <summary>
        /// 商品名称 搜索
        /// </summary>
        public string Keyword { get; set; }

        /// <summary>
        /// 页码 
        /// </summary>
        public int PageIndex { get; set; } = 1;

        /// <summary>
        /// 每页数量 最大100
        /// </summary>
        public int PageSize { get; set; } = 100;
    }
}
