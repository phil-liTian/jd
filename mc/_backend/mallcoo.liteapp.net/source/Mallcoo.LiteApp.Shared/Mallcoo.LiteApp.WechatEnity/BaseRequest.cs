namespace Mallcoo.LiteApp.WechatEnity
{
    public class BaseRequest
    {
        /// <summary>
        /// 请使用第三方平台获取到的该小程序授权的authorizer_access_token
        /// </summary>
        [Newtonsoft.Json.JsonIgnore]
        public string access_token { get; set; }

        public static implicit operator string(BaseRequest o)
        {
            return Newtonsoft.Json.JsonConvert.SerializeObject(o);
        }
    }
}
