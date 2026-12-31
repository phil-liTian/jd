using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Web;

namespace Mc.Park.ClientApp.WebSite.Util
{
    /// <summary>
    /// access_token请求后的JSON返回格式
    /// </summary>
    public class AccessTokenResult
    {
        /// <summary>
        /// 获取到的凭证
        /// </summary>
        public string access_token { get; set; }
        /// <summary>
        /// 凭证有效时间，单位：秒
        /// </summary>
        public int expires_in { get; set; }
    }
    public class WxJsonResult
    {
        public int errcode { get; set; }
        public string errmsg { get; set; }
    }

    /// <summary>
    /// JSAPI Ticket 请求后的JSON返回格式
    /// </summary>
    public class JsAPITicketResult : WxJsonResult
    {
        /// <summary>
        /// 获取到的凭证
        /// </summary>
        public string ticket { get; set; }
        /// <summary>
        /// 凭证有效时间，单位：秒
        /// </summary>
        public int expires_in { get; set; }
    }

    public class AccessToken
    {
        public static string GetAccessToken(string appid, string AppSecret)
        {
            try
            {
                string grant_type = "client_credential";
                var url = string.Format("https://api.weixin.qq.com/cgi-bin/token?grant_type={0}&appid={1}&secret={2}",
                                    grant_type, appid, AppSecret);

                AccessTokenResult result = GetJson<AccessTokenResult>(url);
                return result.access_token;
            }
            catch (Exception ex)
            {
                return "";
            }
        }

        public static string GetJsAPITicket(string appid, string AppSecret)
        {
            try
            {
                string AccessToken = GetAccessToken(appid, AppSecret);
                var url = string.Format("https://api.weixin.qq.com/cgi-bin/ticket/getticket?type=jsapi&access_token={0}", AccessToken);
                JsAPITicketResult result = GetJson<JsAPITicketResult>(url);

                return result.ticket;
            }
            catch (Exception ex)
            {
                return "";
            }
        }

        public static T GetJson<T>(string url, Encoding encoding = null)
        {
            string returnText = HttpGet(url, encoding);


            if (returnText.Contains("errcode"))
            {
                //可能发生错误
                WxJsonResult errorResult = Newtonsoft.Json.JsonConvert.DeserializeObject<WxJsonResult>(returnText);
                if (errorResult.errcode != 0)
                {
                    //发生错误
                    throw new Exception(
                        string.Format("微信请求发生错误！错误代码：{0}，说明：{1}",
                                        errorResult.errcode,
                                        errorResult.errmsg));
                }
            }

            T result = Newtonsoft.Json.JsonConvert.DeserializeObject<T>(returnText);

            return result;
        }

        public static string HttpGet(string url, Encoding encoding = null)
        {
            WebClient wc = new WebClient();
            wc.Encoding = encoding ?? Encoding.UTF8;
            //if (encoding != null)
            //{
            //    wc.Encoding = encoding;
            //}
            return wc.DownloadString(url);
        }

    }
}