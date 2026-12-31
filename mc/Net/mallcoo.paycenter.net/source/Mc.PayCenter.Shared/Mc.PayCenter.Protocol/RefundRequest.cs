using System;
using Raven.Rpc.IContractModel;

namespace Mc.PayCenter.Protocol
{
    /// <summary>
    /// 退款请求参数
    /// </summary>
    public class RefundRequest : RequestModel,ISearchKey
    {
        /// <summary>
        /// 退款单号
        /// </summary>
        public string RefundNo { get; set; }

        /// <summary>
        /// 支付单号
        /// </summary>
        public string OrderNo { get; set; }
        /// <summary>
        /// 退款金额
        /// </summary>
        public decimal Amount { get; set; }
        /// <summary>
        /// 操作员用户ID
        /// </summary>
        public long OperatorUserId { get; set; }
        /// <summary>
        /// 操作员名字
        /// </summary>
        public string OperatorName { get; set; }
        /// <summary>
        /// 退款原因
        /// </summary>
        public string RefundDes { get; set; }
        /// <summary>
        /// 发起退款的应用ID
        /// </summary>
        public int AppId { get; set; }
        /// <summary>
        /// tracing关键字
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return OrderNo;
        }

        /// <summary>
        /// 验证请求参数
        /// </summary>
        public static bool Validate(RefundRequest request,out string errMsg)
        {
            errMsg = "";
            if (request == null)
            {
                errMsg = "对象不能为空";
                return false;
            }
            if (string.IsNullOrEmpty(request.RefundNo))
                errMsg += "必须传入退款单号";
            if (string.IsNullOrEmpty(request.OrderNo))
                errMsg += "必须传入支付单号;";
            if (Math.Round(request.Amount, 2)< 0.01m)
                errMsg += "退款金额必须大于0;";
            //2017-04-14 应用系统有系统退款，不再验证操作员ID
            //if (request.OperatorUserId < 1)
            //    errMsg += "操作员ID不能小于1;";
            return string.IsNullOrEmpty(errMsg);
        }
    }
}
