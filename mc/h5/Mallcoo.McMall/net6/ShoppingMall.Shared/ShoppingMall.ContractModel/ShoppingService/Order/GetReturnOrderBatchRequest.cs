using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.ShoppingService.Order
{
    public class GetReturnOrderBatchRequest: BaseRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 退款订单ID
        /// </summary>
        public List<long> ReturnOrderIds { get; set; }

    }
}
