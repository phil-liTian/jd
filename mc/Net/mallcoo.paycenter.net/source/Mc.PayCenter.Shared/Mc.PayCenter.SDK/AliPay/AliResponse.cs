using Newtonsoft.Json;

namespace Mc.PayCenter.SDK.AliPay
{
    /// <summary>
    /// 支付宝请求响应公共参数
    /// </summary>
    public class AliResponse
    {
        /// <summary>
        /// 网关返回码
        /// </summary>
        [HttpParam("code")]
        [JsonProperty("code")]
        public string Code { get; set; }
        /// <summary>
        /// 网关返回描述
        /// </summary>
        [HttpParam("msg")]
        [JsonProperty("msg")]
        public string Msg { get; set; }
        /// <summary>
        /// 业务返回码
        /// </summary>
        [JsonProperty("sub_code")]
        [HttpParam("sub_code")]
        public string SubCode { get; set; }
        /// <summary>
        /// 业务返回描述
        /// </summary>
        [JsonProperty("sub_msg")]
        [HttpParam("sub_msg")]
        public string SubMsg { get; set; }
        /// <summary>
        /// 签名
        /// </summary>
        [JsonProperty("sign")]
        [HttpParam("sign",false)]
        public string Sign { get;set; }
        /// <summary>
        /// 支付宝响应数据方法名称，实体内容会包在这个方法名的属性中
        /// </summary>
        public string ResponseName { get; set; }
    }
}
