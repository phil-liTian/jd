using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.ShoppingService.Refund
{
    /// <summary>
    /// 退款通知请求
    /// </summary>
    public class RefundNotifyRequest : SignBaseRequest
    {
        /// <summary>
        /// 支付中心退款单ID
        /// </summary>
        public string RefundId { get; set; }
        /// <summary>
        /// 退款单号
        /// </summary>
        public string RefundNo { get; set; }
        /// <summary>
        /// 第三方退款单号
        /// </summary>
        public string TransactionId { get; set; }
        /// <summary>
        ///  退款时间
        /// </summary>
        public DateTime RefundTime { get; set; }
        /// <summary>
        /// 退款是否成功
        /// </summary>
        public bool Success { get; set; }
        /// <summary>
        /// 退款失败原因
        /// </summary>
        public string ErrMsg { get; set; }

        /// <summary>
        /// 通知来源
        /// </summary>
        public NotifySource NotifySource { get; set; }

        /// <summary>
        /// 是否检查Redis锁
        /// </summary>
        public bool IsCheckLock { get; set; }

        /// <summary>
        /// 是否是线下处理
        /// </summary>
        public bool IsOffline { get; set; }
    }
}
