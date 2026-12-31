using ShoppingMall.ContractModel.ThirdPlatform.Request;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.ThirdPlatform.ChengQuan.Request
{
    /// <summary>
    /// 退单 仅支持京东plus
    /// </summary>
    public class VirtualOrderRefundRequest: BaseForVirtualRequest
    {
        /// <summary>
        /// 第三方单号（唯一）
        /// </summary>
        public string ThirdOrderID { get; set; }

        /// <summary>
        /// 操作账号id
        /// </summary>
        public long OperatorID { get; set; }

        /// <summary>
        /// 操作人
        /// </summary>
        public string Operator { get; set; }
    }
}
