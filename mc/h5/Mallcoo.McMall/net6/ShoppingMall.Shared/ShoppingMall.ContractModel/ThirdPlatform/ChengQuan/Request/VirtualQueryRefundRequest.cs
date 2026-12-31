using ShoppingMall.ContractModel.ThirdPlatform.Request;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.ThirdPlatform.ChengQuan.Request
{
    /// <summary>
    /// 退单查询
    /// </summary>
    public class VirtualQueryRefundRequest: BaseForVirtualRequest
    {
        /// <summary>
        /// 第三方单号
        /// </summary>
        public string ThirdOrderID { get; set; }


    }
}
