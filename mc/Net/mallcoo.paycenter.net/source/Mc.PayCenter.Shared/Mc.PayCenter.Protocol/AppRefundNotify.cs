using System;
using Mc.PayCenter.Enum;
using Raven.Rpc.IContractModel;

namespace Mc.PayCenter.Protocol
{
    /// <summary>
    /// 支付中心退款通知应用系统参数
    /// </summary>
    public class AppRefundNotify:RequestModel,ISearchKey
    {
        /// <summary>
        /// 支付中心退款单ID
        /// </summary>
        public string RefundId { get; set; }
        /// <summary>
        /// 退款单号
        /// </summary>
        public string RefundNo { get; set; }
        ///// <summary>
        ///// 支付单ID
        ///// </summary>
        //public string OrderNo { get; set; }
        /// <summary>
        /// 第三方退款单号
        /// </summary>
        public string TransactionId { get; set; }
        ///// <summary>
        ///// 退款金额
        ///// </summary>
        //public decimal RefundAmount { get; set; }
        /// <summary>
        /// 退款时间
        /// </summary>
        public DateTime RefundTime { get; set; }
        ///// <summary>
        ///// 接收退款账户
        ///// </summary>
        //public string ReciveAccount { get; set; }
        ///// <summary>
        ///// 退款失败错误码
        ///// </summary>
        //public string ErrCode { get; set; }
        /// <summary>
        /// 退款是否成功
        /// </summary>
        public bool Success { get; set; }
        /// <summary>
        /// 退款失败原因
        /// </summary>
        public string ErrMsg { get; set; }
        ///// <summary>
        ///// 退款原因
        ///// </summary>
        //public string RefundDes { get; set; }
        ///// <summary>
        ///// 退款类型 （1系统自动退款，2申请退款）
        ///// </summary>
        //public RefundType RefundType { get; set; }
        ///// <summary>
        ///// 退款状态
        ///// </summary>
        //public RefundState RefundState { get; set; }

        ///// <summary>
        ///// 转入手动退款原因
        ///// </summary>
        //public string ManualReson { get; set; }

        ///// <summary>
        ///// 手动退款单状态
        ///// </summary>
        //public ManualRefundState ManualState { get; set; }
        ///// <summary>
        ///// 手动退款处理时间
        ///// </summary>
        //public DateTime ProcessDate { get; set; }
        ///// <summary>
        ///// 手动退款单备注(取消的原因)
        ///// </summary>
        //public string ManualRemark { get; set; }
        ///// <summary>
        ///// 异常支付错误码
        ///// </summary>
        //public int ExceptionCode { get; set; }
        ///// <summary>
        ///// 手动退款渠道
        ///// </summary>
        //public string ManualRefundChannel { get; set; }
        ///// <summary>
        ///// 退款渠道
        ///// </summary>
        //public int RefundChannel { get; set; }
        ///// <summary>
        ///// 手动退款处理用户ID
        ///// </summary>
        //public long ProcesserUserId { get; set; }
        ///// <summary>
        ///// 手动退款处理人
        ///// </summary>
        //public string ProcesserName { get; set; }
        /// <summary>
        /// tracing关键字
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return RefundId;
        }
    }
}
