using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Pay;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK
{
    /// <summary>
    /// 江苏银行退款请求参数
    /// </summary>
    public class JsbRefundRequest : JsbPayRequestBase
    {
        /// <summary>
        /// 接口名称
        /// </summary>
        [HttpParam("service")]
        [JsonProperty("service")]
        public string service { get; set; }

        /// <summary>
        /// 商户订单号--32位
        /// </summary>
        [HttpParam("outTradeNo")]
        [JsonProperty("outTradeNo")]
        public string outTradeNo { get; set; }
        /// <summary>
        /// 平台订单号
        /// </summary>
        [HttpParam("orderNo")]
        [JsonProperty("orderNo")]
        public string orderNo { get; set; }
        /// <summary>
        /// 商户退款单号
        /// </summary>
        [HttpParam("outRefundNo")]
        [JsonProperty("outRefundNo")]
        public string outRefundNo { get; set; }

        /// <summary>
        /// 交易类型,1-e融支付,2-微信,3-支付宝,4-银联（商户静态码主扫支付不支持）
        /// </summary>
        [HttpParam("tradeType")]
        [JsonProperty("tradeType")]
        public string tradeType { get; set; }

        /// <summary>
        /// 退款金额
        /// </summary>
        [HttpParam("refundAmt")]
        [JsonProperty("refundAmt")]
        public string refundAmt { get; set; }
        /// <summary>
        /// 退款原因
        /// </summary>
        [HttpParam("refundReason")]
        [JsonProperty("refundReason")]
        public string refundReason { get; set; }

        /// <summary>
        ///终端编号
        /// </summary>
        [HttpParam("deviceNo")]
        [JsonProperty("deviceNo")]
        public string deviceNo { get; set; }

        /// <summary>
        /// 终端IP
        /// </summary>
        [HttpParam("mchIp")]
        [JsonProperty("mchIp")]
        public decimal mchIp { get; set; }

        /// <summary>
        /// 备用字段1，操作员编号
        /// </summary>
        [HttpParam("extfld1")]
        [JsonProperty("extfld1")]
        public string extfld1 { get; set; }
        /// <summary>
        /// 备用字段2
        /// </summary>
        [HttpParam("extfld2")]
        [JsonProperty("extfld2")]
        public string extfld2 { get; set; }


        /// <summary>
        /// 备用字段3
        /// </summary>
        [HttpParam("extfld3")]
        [JsonProperty("extfld3")]
        public string extfld3 { get; set; }

        /// <summary>
        /// DLL的版本号
        /// </summary>
        [HttpParam("dllVersion")]
        [JsonProperty("dllVersion")]
        public string dllVersion { get; set; }

        /// <summary>
        /// DLL的操作系统
        /// </summary>
        [HttpParam("dllSystem")]
        [JsonProperty("dllSystem")]
        public string dllSystem { get; set; }
        /// <summary>
        /// 加载数据
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        public JsbRefundRequest(RefundOrder order, JsbPayAccount account, PaymentOrder paymentOrder) : base(account)
        {
            refundReason = order.RefundDes;
            refundAmt = order.RefundAmount.ToString();
            outRefundNo = order.Id;
            outTradeNo = paymentOrder.Id;
            service = "payRefund";
        }
    }
}
