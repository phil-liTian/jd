using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.ThirdPlatform.ChengQuan.Response
{
    /// <summary>
    /// 退单返回数据
    /// </summary>
    public class VirtualOrderRefundModel
    {
        /// <summary>
        /// 第三方单号（唯一）
        /// </summary>
        public string ThirdOrderID { get; set; }

        /// <summary>
        /// 京东退单号
        /// </summary>
        public string RefundNo { get; set; }

        /// <summary>
        /// 状态 10 退单中 20 退单成功  30 退单失败
        /// </summary>
        public int State { get; set; }
    }
}
