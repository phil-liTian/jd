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
    /// 订单查询接口
    /// </summary>
    public class CmbOrderQueryData : ICmbRequestData
    {
        /// <summary>
        /// 请求时间,商户发起该请求的当前时间，精确到秒。 格式：yyyyMMddHHmmss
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
        /// 查询类型，A：按银行订单流水号查询  B：按商户订单日期和订单号查询；
        /// </summary>
        [HttpParam("type")]
        public string type { get; set; }

        /// <summary>
        /// 银行订单流水号,type=A时必填
        /// </summary>
        [HttpParam("bankSerialNo")]
        public string bankSerialNo { get; set; }

        /// <summary>
        /// 商户订单日期，格式：yyyyMMdd
        /// </summary>
        [HttpParam("date")]
        public string date { get; set; }

        /// <summary>
        /// type=B时必填商户订单号
        /// </summary>
        [HttpParam("orderNo")]
        public string orderNo { get; set; }

        /// <summary>
        /// 商户结账系统的操作员号
        /// </summary>
        [HttpParam("operatorNo")]
        public string operatorNo { get; set; }


        public void AssembleData<TOrder>(CmbPayAccount account, TOrder _order)
        {
            PaymentOrder order = _order as PaymentOrder;
            var now = System.DateTime.Now;
            dateTime = now.ToString("yyyyMMddHHmmss");
            branchNo = account.BranchNo;
            merchantNo = account.MerchantNo;
            type = "B";
            bankSerialNo = "";
            date = order.CreateTime.ToString("yyyyMMdd");
            orderNo = order.Id;
            operatorNo ="";
        }
    }
}
