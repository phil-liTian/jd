using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.ShoppingService.Order
{
    public class GetOrderInfoBatchRequest: BaseRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 订单ID
        /// </summary>
        public List<long> OrderIds { get; set; }

    }
}
