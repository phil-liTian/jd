using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.Custom.request
{
    /// <summary>
    /// 批量下单退款
    /// </summary>
    public class BCustomDeliveredRequest: BaseRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 退款单ID
        /// </summary>
        public long BCReturnOrderID { get; set; }

        /// <summary>
        /// 操作人
        /// </summary>
        public string Operator { get; set; }

        /// <summary>
        /// 操作人
        /// </summary>
        public long OperatorID { get; set; }
    }
}
