using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.BusinessModel.Request
{
    public class ProductByIdsRequest
    {
        public long MallID { get; set; }
        /// <summary>
        /// 商品id集合
        /// </summary>
        public List<long> ProductIDs { get; set; }
    }
}
