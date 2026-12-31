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
    public class BCApplyReturnOrderRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 批量订单ID
        /// </summary>
        public long BCOrderID { get; set; }

        /// <summary>
        /// 退款说明
        /// </summary>
        public string ReturnNote { get; set; }

        /// <summary>
        /// 退款原因
        /// </summary>
        public string ReturnReason { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 操作人
        /// </summary>
        public string Operator { get; set; }

        /// <summary>
        /// 操作人
        /// </summary>
        public long OperatorID { get; set; }

        /// <summary>
        /// 是否强制自动退款（true 不读配置）
        /// </summary>
        public bool ForceAutoRefund { get; set; }
    }
}
