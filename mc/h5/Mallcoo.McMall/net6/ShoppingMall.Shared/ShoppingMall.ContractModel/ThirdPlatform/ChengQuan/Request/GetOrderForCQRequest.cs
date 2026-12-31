using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.ThirdPlatform.Request
{
    /// <summary>
    /// 订单详情
    /// </summary>
    public class GetOrderForCQRequest:BaseForVirtualRequest
    {
        /// <summary>
        /// 业务单号
        /// </summary>
        public string ThirdOrderID { get; set; }
    }
}
