using Newtonsoft.Json;

namespace Mc.PayCenter.SDK.WxBusinessCircle
{
    /// <summary>
    /// 商圈积分授权查询返回参数
    /// </summary>
    public class QueryUserAuthResult : WxBusinessCircleBaseResult
    {
        /// <summary>
        /// 用户openid
        /// </summary>
        [JsonProperty("openid")]
        public string Openid { get; set; }
        /// <summary>
        /// 授权状态
        /// </summary>
        [JsonProperty("authorize_state")]
        public string Authorize_State { get; set; }
        /// <summary>
        /// 授权时间 
        /// </summary>
        [JsonProperty("authorize_time")]
        public string Authorize_Time { get; set; }

        /// <summary>
        /// 取消授权时间 
        /// </summary>
        [JsonProperty("deauthorize_time")]
        public string Deauthorize_Time { get; set; }
    }
}
