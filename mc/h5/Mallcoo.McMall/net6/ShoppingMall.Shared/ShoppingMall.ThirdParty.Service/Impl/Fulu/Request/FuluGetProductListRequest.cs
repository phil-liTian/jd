using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.Fulu.Request
{
    /// <summary>
    /// 获取商品列表
    /// </summary>
    public class FuluGetProductListRequest
    {
        /// <summary>
        /// 商品编号
        /// </summary>
        public long productId { get; set; }

        /// <summary>
        /// 商品名称
        /// </summary>
        public string productName { get; set; }

        /// <summary>
        /// 商品类型：卡密、直充
        /// </summary>
        public string productType { get; set; }
        /// <summary>
        /// 面值 
        /// </summary>
        public string faceValue { get; set; } 

    }
}
