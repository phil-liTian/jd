using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Pay;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.CmbPay
{
    public class NoSecRefundOrderQueryData : ICmbRequestData
    {
        /// <summary>
        /// 请求时间,商户发起该请求的当前时间，精确到秒。 格式：yyyyMMddHHmmss
        /// </summary>
        [HttpParam("dateTime")]
        public string dateTime { get; set; }
        /// <summary>
        /// 交易码，固定为CMDB
        /// </summary>
        [HttpParam("txCode")]
        public string txCode { get; set; }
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
        /// 原商户交易日期，格式：yyyyMMdd
        /// </summary>
        [HttpParam("origDate")]
        public string origDate { get; set; }
        /// <summary>
        /// 原商户交易流水
        /// </summary>
        [HttpParam("origMerchantSerialNo")]
        public string origMerchantSerialNo { get; set; }
        /// <summary>
        /// type=B时必填商户订单号
        /// </summary>
        [HttpParam("agrNo")]
        public string agrNo { get; set; }
        public void AssembleData<TOrder>(CmbPayAccount account, TOrder _order)
        {
            RefundOrder order = _order as RefundOrder;
            var now = System.DateTime.Now;
            dateTime = now.ToString("yyyyMMddHHmmss");
            txCode = "CMDB";
            branchNo = account.BranchNo;
            merchantNo = account.MerchantNo;
            origDate = order.CreateTime.ToString("yyyyMMdd");
            origMerchantSerialNo = order.Id;
            string _userid = order.ApplyUser.ToString();//为了可以让未登录的用户使用招行一网通情况
            if (order.ApplyUser == 0)
            {
                _userid = Guid.NewGuid().ToString("N").Substring(0, 20); ;
            }
            agrNo = "CMB" + order.MallId + _userid;
        }
    }
}
