using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel
{
    /// <summary>
    /// 获取商品标签接口参数
    /// </summary>
    public class GetProductLabelRequest
    {
        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// 商品Id 集合
        /// </summary>
        public List<long> ProductIds { get; set; }

        /// <summary>
        /// 是否包含查询库存
        /// </summary>
        public bool IncludeStore { get; set; }

    }
}
