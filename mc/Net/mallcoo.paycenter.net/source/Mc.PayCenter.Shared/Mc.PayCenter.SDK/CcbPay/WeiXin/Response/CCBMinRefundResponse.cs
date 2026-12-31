using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Mc.PayCenter.SDK.CcbPay
{
    [XmlRootAttribute("TX", Namespace = "", IsNullable = false)]
    public class CCBMinRefundResponse
    {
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
        /// TX_CODE
        /// </summary>
        [HttpParam("TX_CODE")]
        [JsonProperty("TX_CODE")]
        public string TX_CODE { get; set; }

        /// <summary>
        /// 返回码说明
        /// </summary>
        [HttpParam("RETURN_MSG")]
        [JsonProperty("RETURN_MSG")]
        public string RETURN_MSG { get; set; }

        /// <summary>
        /// 返回码
        /// </summary>
        [HttpParam("RETURN_CODE")]
        [JsonProperty("RETURN_CODE")]
        public string RETURN_CODE { get; set; }

        /// <summary>
        /// 语言
        /// </summary>
        [JsonProperty("LANGUAGE")]
        public string LANGUAGE { get; set; }




        /// <summary>
        /// 订单信息
        /// </summary>
        public TX_INFO TX_INFO { get; set; }
    }

    public class TX_INFO
    {
        /// <summary>
        /// 订单号
        /// </summary>
        [JsonProperty("ORDER_NUM")]
        public string ORDER_NUM { get; set; }
        /// <summary>
        /// 支付金额
        /// </summary>
        [JsonProperty("PAY_AMOUNT")]
        public string PAY_AMOUNT { get; set; }
        /// <summary>
        /// 退款金额
        /// </summary>
        [JsonProperty("AMOUNT")]
        public string AMOUNT { get; set; }
        /// <summary>
        /// 备注1
        /// </summary>
        [JsonProperty("REM1")]
        public string REM1 { get; set; }
        /// <summary>
        /// 备注2
        /// </summary>
        [JsonProperty("REM2")]
        public string REM2 { get; set; }

    }
}
