using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.ThirdPlatform.ChengQuan.Model
{
    /// <summary>
    /// 获取退款信息
    /// </summary>
    public class VirtualQueryRefundModel
    {
        /// <summary>
        /// 第三方单号
        /// </summary>
        public string ThirdOrderID { get; set; }

        /// <summary>
        /// 退单状态 10 退款中 20 退单成功  30 退单失败
        /// </summary>
        public int State { get; set; }

        /// <summary>
        /// 失败原因
        /// </summary>
        public string FailMsg { get; set; }

        /// <summary>
        /// 退单单号
        /// </summary>
        public string RefundNo { get; set; }
    }
}
