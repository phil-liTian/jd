using Mc.PayCenter.Entity;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK
{
    /// <summary>
    /// 江苏银行退款查询请求参数
    /// </summary>
    public class JsbRefundQueryRequest: JsbPayRequestBase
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
        /// 交易类型,1-e融支付,2-微信,3-支付宝,4-银联（商户静态码主扫支付不支持）
        /// </summary>
        [HttpParam("tradeType")]
        [JsonProperty("tradeType")]
        public string tradeType { get; set; }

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
        public JsbRefundQueryRequest(RefundOrder order, JsbPayAccount account) : base(account)
        {
            service = "payCheck";
            outTradeNo = order.Id;
            deviceNo = "123123";
        }


    }
}
