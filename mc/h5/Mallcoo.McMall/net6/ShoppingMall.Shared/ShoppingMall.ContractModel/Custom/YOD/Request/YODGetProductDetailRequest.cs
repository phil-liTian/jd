using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.Custom.YOD.Request
{
    /// <summary>
    /// 酉无忌获取商品详情接口入参
    /// </summary>
    public class YODGetProductDetailRequest
    {

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商品Id
        /// </summary>
        public long ProductID { get; set; }
       
    }

    
}
