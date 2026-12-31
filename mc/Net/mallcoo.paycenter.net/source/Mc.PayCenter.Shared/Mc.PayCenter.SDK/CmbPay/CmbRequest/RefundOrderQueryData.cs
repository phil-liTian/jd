using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Pay;

namespace Mc.PayCenter.SDK.CmbPay
{
    /// <summary>
    /// 退款订单查询
    /// </summary>
    public class RefundOrderQueryData : ICmbRequestData
    {
        /// <summary>
        /// 商户发起该请求的当前时间，精确到秒 格式:yyyyMMddHHmmss
        /// </summary>
        [HttpParam("dateTime")]
        public string dateTime { get; set; }

        /// <summary>
        /// 商户分行号，4位数字
        /// </summary>
        [HttpParam("branchNo")]
        public string branchNo { get; set; }

        /// <summary>
        /// 商户号，6位数字
        /// </summary>
        [HttpParam("merchantNo")]
        public string merchantNo { get; set; }

        /// <summary>
        /// 查询类型  A：按银行退款流水号查单笔   B：按商户订单号+商户退款流水号查单笔  C: 按商户订单号查退款
        /// </summary>
        [HttpParam("type")]
        public string type { get; set; }

        /// <summary>
        /// 商户订单号
        /// </summary>
        [HttpParam("orderNo")]
        public string orderNo { get; set; }

        /// <summary>
        /// 商户订单日期，格式：yyyyMMdd
        /// </summary>
        [HttpParam("date")]
        public string date { get; set; }

        /// <summary>
        /// 商户退款流水号长度不超过20位1.商户送商户退款流水号查单笔；2.商户不送商户退款流水号，查退款订单；
        /// </summary>
        [HttpParam("merchantSerialNo")]
        public string merchantSerialNo { get; set; }

        /// <summary>
        /// 	银行退款流水号长度不超过20位
        /// </summary>
        [HttpParam("bankSerialNo")]
        public string bankSerialNo { get; set; }

        public void AssembleData<TOrder>(CmbPayAccount account, TOrder _order)
        {
            RefundOrder order = _order as RefundOrder;
            var now = System.DateTime.Now;
            dateTime = now.ToString("yyyyMMddHHmmss");
            branchNo = account.BranchNo;
            merchantNo = account.MerchantNo;
            type = "A";
            orderNo = "";
            date = order.CreateTime.ToString("yyyyMMdd");
            merchantSerialNo = "";
            bankSerialNo = order.RefundTransactionId;
        }
    }
}
