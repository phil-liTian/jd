using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Request
{

    /// <summary>
    /// 获取商品拓展信息接口参数
    /// </summary>
    public class GetExpandForListRequest
    {
        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// 商品Id 集合
        /// </summary>
        public List<long> ProductIds { get; set; }
    }
}
