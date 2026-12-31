using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Pay;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.CcbPay
{
    public class CCBMinRefundRequest
    {
        /// <summary>
        /// 请求序列码
        /// </summary>
        [JsonProperty("REQUEST_SN")]
        public string REQUEST_SN { get; set; }
        /// <summary>
        /// 商户号
        /// </summary>
        [JsonProperty("CUST_ID")]
        public string CUST_ID { get; set; }
        /// <summary>
        /// 操作员号
        /// </summary>
        [JsonProperty("USER_ID")]
        public string USER_ID { get; set; }
        /// <summary>
        /// 交易密码
        /// </summary>
        [JsonProperty("PASSWORD")]
        public string PASSWORD { get; set; }
        /// <summary>
        /// TX_CODE
        /// </summary>
        [JsonProperty("TX_CODE")]
        public string TX_CODE { get; set; }

        /// <summary>
        /// 语言
        /// </summary>
        [JsonProperty("LANGUAGE")]
        public string LANGUAGE { get; set; }
        /// <summary>
        /// 退款金额
        /// </summary>
        [JsonProperty("MONEY")]
        public string MONEY { get; set; }
        /// <summary>
        /// 订单号码
        /// </summary>
        [JsonProperty("ORDER")]
        public string ORDER { get; set; }
        /// <summary>
        /// 退款流水号
        /// </summary>
        [JsonProperty("REFUND_CODE")]
        public string REFUND_CODE { get; set; }
        /// <summary>
        /// 签名信息
        /// </summary>
        [JsonProperty("SIGN_INFO")]
        public string SIGN_INFO { get; set; }

        /// <summary>
        /// 签名CA信息
        /// </summary>
        [JsonProperty("SIGNCERT")]
        public string SIGNCERT { get; set; }



        public CCBMinRefundRequest(RefundOrder order, CCBWxPayAccount account)
        {
            LANGUAGE = "CN";
            SIGNCERT = "";
            SIGN_INFO = "";
            TX_CODE = "5W1004";
            REQUEST_SN = order.Id.Substring(order.Id.Length - 16);
            ORDER = order.PayOrderId;
            PASSWORD = account.PayPwd;
            USER_ID = account.UserId;
            CUST_ID = account.MerChantId;
            MONEY = order.RefundAmount.ToString();
            REFUND_CODE = order.Id.Substring(order.Id.Length - 15);
        }
    }
}
