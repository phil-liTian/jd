using Mallcoo.LiteApp.Business.Http;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Business
{
    public class JdMiniHelper
    {
        /// <summary>
        /// 得到微信openid
        /// </summary>
        /// <returns></returns>
        public static async Task<Dictionary<string, string>> GetAccessToken(string appId, string appSecrect, string authCode)
        {
            var url = $"https://open-oauth.jd.com/oauth2/access_token?app_key={appId}&app_secret={appSecrect}&grant_type=authorization_code&code={authCode}";
            string response = await HttpUtil.GetAsync(url);
            var obj = JObject.Parse(response);
            if (response.Contains("errmsg"))
            {
                throw new Exception(obj["errmsg"]?.ToString());
            }
            Dictionary<string, string> dict = new Dictionary<string, string>();
            dict.Add("access_token", obj["access_token"]?.ToString());
            dict.Add("open_id", obj["open_id"]?.ToString());
            dict.Add("xid", obj["xid"]?.ToString());
            return dict;
        }
    }
}
