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
    /// 退款请求
    /// </summary>
    public class RefundData : ICmbRequestData
    {
        /// <summary>
        /// 商户发起该请求的当前时间，精确到秒。 格式：yyyyMMddHHmmss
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
        /// 商户订单日期，支付时的订单日期  格式：yyyyMMdd
        /// </summary>
        [HttpParam("date")]
        public string date { get; set; }

        /// <summary>
        /// 商户订单号，支付时的订单号
        /// </summary>
        [HttpParam("orderNo")]
        public string orderNo { get; set; }

        /// <summary>
        /// 退款流水号,商户生成，同一笔订单内，同一退款流水号只能退款一次。可用于防重复退款。
        /// </summary>
        [HttpParam("refundSerialNo")]
        public string refundSerialNo { get; set; }

        /// <summary>
        /// 退款金额,格式xxxx.xx
        /// </summary>
        [HttpParam("amount")]
        public string amount { get; set; }

        /// <summary>
        /// 退款描述
        /// </summary>
        [HttpParam("desc")]
        public string desc { get; set; }

        /// <summary>
        /// 商户结账系统的操作员号
        /// </summary>
        [HttpParam("operatorNo")]
        public string operatorNo { get; set; }

        /// <summary>
        /// 操作员密码加密算法 RC4  DES
        /// </summary>
        [HttpParam("encrypType")]
        public string encrypType { get; set; }

        /// <summary>
        /// 操作员登录密码。
        /// </summary>
        [HttpParam("pwd")]
        public string pwd { get; set; }

        public void AssembleData<TOrder>(CmbPayAccount account, TOrder _order)
        {
            RefundOrder order = _order as RefundOrder;
            var now = System.DateTime.Now;
            dateTime = now.ToString("yyyyMMddHHmmss");
            branchNo = account.BranchNo;
            merchantNo = account.MerchantNo;
            date = now.ToString("yyyyMMdd");
            orderNo = order.PayOrderId;
            refundSerialNo = order.Id.Substring(order.Id.Length - 20);
            amount = order.RefundAmount.ToString();
            desc = order.RefundDes;
            operatorNo = "";
            encrypType = "";
            pwd = "";

        }
    }
}
