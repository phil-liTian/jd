using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.ReturnOrder.Response
{
    /// <summary>
    /// 自动退款 接口返回值Model
    /// </summary>
    public class AutoRefundModel
    {

        /// <summary>
        /// 退款单ID
        /// </summary>
        public long ReturnOrderID { get; set; }

        /// <summary>
        /// 退款单明细ID
        /// </summary>
        public long ReturnOrderDetailID { get; set; }
    }
}
