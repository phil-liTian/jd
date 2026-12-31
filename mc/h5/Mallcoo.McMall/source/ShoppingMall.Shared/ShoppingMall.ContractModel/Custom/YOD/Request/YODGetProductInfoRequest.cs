using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.Custom.YOD.Request
{
    /// <summary>
    /// 商品基本信息
    /// </summary>
    public class YODGetProductInfoRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商品id 集合
        /// </summary>
        public List<long> ProductIDs { get; set; }
    }
}
