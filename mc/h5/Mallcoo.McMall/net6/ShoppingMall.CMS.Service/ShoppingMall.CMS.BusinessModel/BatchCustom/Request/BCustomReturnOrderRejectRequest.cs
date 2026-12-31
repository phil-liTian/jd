using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.BatchCustom.Request
{
    /// <summary>
    /// 退款单驳回
    /// </summary>
    public class BCustomReturnOrderRejectRequest
    {

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 退单ID
        /// </summary>
        public long ReturnOrderID { get; set; }

        /// <summary>
        /// 驳回原因
        /// </summary>
        public string Reason { get; set; }
    }
}
