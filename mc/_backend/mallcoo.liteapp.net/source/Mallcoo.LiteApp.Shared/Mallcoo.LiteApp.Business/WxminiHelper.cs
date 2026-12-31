using Mallcoo.LiteApp.Business.Http;
using Newtonsoft.Json.Linq;

namespace Mallcoo.LiteApp.Business
{
    public class WxminiHelper
    {
        /// <summary>
        /// 得到微信openid
        /// </summary>
        /// <returns></returns>
        public static async Task<Dictionary<string, string>> GetWxminiOpenID(string appId, string appSecrect, string authCode)
        {
            var url = $"https://api.weixin.qq.com/sns/jscode2session?appid={appId}&secret={appSecrect}&js_code={authCode}&grant_type=authorization_code";
            string response = await HttpUtil.GetAsync(url);
            var obj = JObject.Parse(response);
            if (response.Contains("errmsg"))
            {
                throw new Exception(obj["errmsg"]?.ToString());
            }
            Dictionary<string, string> dict = new Dictionary<string, string>();
            dict.Add("openid", obj["openid"]?.ToString());
            dict.Add("unionid", obj["unionid"]?.ToString());
            dict.Add("session_key", obj["session_key"]?.ToString());
            return dict;
        }
    }
}
