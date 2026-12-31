using Newtonsoft.Json;

namespace Mc.PayCenter.SDK.CmbPay
{
    /// <summary>
    /// 公钥查询结果
    /// </summary>
    public class PubKeyModel
    {
        /// <summary>
        /// 处理结果,SUC0000：请求处理成功  其他：请求处理失败
        /// </summary>
        [HttpParam("rspCode")]
        [JsonProperty("rspCode")]
        public string RspCode { get; set; }

        /// <summary>
        /// 详细信息,失败时返回具体失败原因
        /// </summary>
        [HttpParam("rspMsg")]
        [JsonProperty("rspMsg")]
        public string RspMsg { get; set; }

        /// <summary>
        /// 用Base64编码的招行公钥
        /// </summary>
        [HttpParam("fbPubKey")]
        [JsonProperty("fbPubKey")]
        public string FbPubKey { get; set; }

        /// <summary>
        /// 响应时间,银行返回该数据的时间  格式：yyyyMMddHHmmss
        /// </summary>
        [HttpParam("dateTime")]
        [JsonProperty("dateTime")]
        public string DateTime { get; set; }
    }
}
