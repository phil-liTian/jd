using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel
{
    /// <summary>
    /// 页面管理组件 接口 获取指定聚合分类下的商品接口参数
    /// </summary>
    public class GetChosenProductsRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallId { get; set; }
        /// <summary>
        /// 聚合分类Id
        /// </summary>
        public long CId { get; set; }

        /// <summary>
        /// 单页数量
        /// </summary>
        public int PageSize { get; set; }

        public GetChosenProductsRequest() {
            PageSize = 6;
        }
    }
}
