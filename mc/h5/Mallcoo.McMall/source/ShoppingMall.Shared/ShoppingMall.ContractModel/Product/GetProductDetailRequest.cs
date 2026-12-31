using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.Product
{
    /// <summary>
    /// 根据id集合获取商品信息
    /// </summary>
    public class GetProductDetailRequest
    {
        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// 商品Id
        /// </summary>
        public List<long> ProductIdList { get; set; }
    }
}
