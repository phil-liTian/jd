using Mc.Mobile.WebSite.Util;
using Mc.Park.ClientApp.WebSite.Filters;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace Mc.Park.ClientApp.WebSite.Controllers
{
    public class OauthController : BaseController
    {
        [NonAction]
        public static string GetAuthorizeUrl(string appId, string redirectUrl, string state)
        {
            var url = $"https://open.weixin.qq.com/connect/oauth2/authorize?appid={appId}&redirect_uri={redirectUrl}&response_type=code&scope=snsapi_base&state={state}#wechat_redirect";
            return url;
        }

        public ActionResult oauth(string redirecturl, string cookiename)
        {
            bool isTest = false;//(WebConfig.SiteDomain_Park_WebSite.IndexOf("m-t") > -1)
            var prefix = WebConfig.SiteDomain_Park_WebSite.ToLower();
            if (!prefix.StartsWith("http") && !string.IsNullOrWhiteSpace(prefix))
            {
                prefix = "https:" + prefix;
            }
            if (string.IsNullOrEmpty(redirecturl))
            {
                redirecturl = $"{prefix}{MallID}/";
            }
            if (redirecturl.Contains("from") && redirecturl.Contains("isappinstalled"))
            {
                int index = redirecturl.IndexOf("from");
                redirecturl = redirecturl.Substring(0, index);
            }

            var backUrl = prefix + MallID + "/Oauth/grantback?cookiename=" + cookiename;

            string tempurl = WebUtility.UrlDecode(redirecturl), resultUrl = string.Empty;
            var tempArr = tempurl.Split('?');
            if (tempArr != null && tempArr.Length > 1)
            {
                var tempQueryArr = tempArr[1].Split('&');
                if (tempQueryArr != null && tempQueryArr.Length > 1)
                {
                    Dictionary<string, string> dic = new Dictionary<string, string>();
                    foreach (var item in tempQueryArr)
                    {
                        var itemArr = item.Split('=');
                        if (itemArr.Length > 1)
                        {
                            if (!dic.Keys.Contains(itemArr[0]))
                            {
                                dic.Add(itemArr[0], itemArr[1]);
                            }
                        }
                    }
                    resultUrl = $"{tempArr[0]}?wx_auth_params={Newtonsoft.Json.JsonConvert.SerializeObject(dic)}";
                    resultUrl = WebUtility.UrlEncode(resultUrl);
                    string urlTemp = GetAuthorizeUrl(
                (DictionaryUtil.GetWXApp(isTest).Item1)
                , WebUtility.UrlEncode(backUrl), (resultUrl));
                    return Redirect(urlTemp);
                }
                else if (tempurl.IndexOf("formurl=/views/park/") > -1)
                {
                    // 处理小程序路径编码问题
                    var indexForm = tempurl.IndexOf("formurl=/views/park/");
                    tempurl = tempurl.Substring(indexForm);
                    if (tempurl.IndexOf('?') > -1)
                    {
                        redirecturl = WebUtility.UrlEncode(redirecturl);
                    }
                }
            }
            string url = GetAuthorizeUrl(
                (DictionaryUtil.GetWXApp(isTest).Item1)
                , WebUtility.UrlEncode(backUrl), (redirecturl));
            return Redirect(url);
        }

        public async Task<ActionResult> grantback(string code, string state, string cookiename)
        {
            string openid = "";
            //state = "http%3a%2f%2fpark3.m-t.mallcoo.cn%2f10070%2fParkFee%2fFeeDetails%3fwx_auth_params%3d%7b%22pid%22%3a%22302%22%2c%22plate%22%3a%22null%22%2c%22barcode%22%3a%22%22%7d";
            // state = "https://m-t.mallcoo.cn/a/parking/10008/Oauth/FWSIdentity?formurl=%2Fviews%2Fpark%2FParkFee%2FFeeDetails%2FFeeDetails%3FmallId%3D10008%26pid%3D437%26plate%3D%25E6%25B2%25AAY73737%26barcode%3D%26pageUrl%3Dhttps%253A%252F%252Fm-t.mallcoo.cn%252Fa%252Fparking%252F10008%252FParkFee%252FFeeDetails%253Fpid%253D437%2526plate%253D%2525E6%2525B2%2525AAY73737%2526barcode%253D&uin=MTExMTYxMDkxOA%3D%3D&key=eb5d8e6fc75609330d0d023d7efc584e60efa2e4bd64ec13ae3fe88c1319838e0d0eac3c994af8fc897e96be7a8b59ec&pass_ticket=TA1eiS9tQxp7nRWaf0AnNL7dLRLy37YpfIDh+lBICYXdsZ7SegPN0mGp+3l8gEZF9qX7EkOHMSkgZKw9dm9vpg==";
            string url = WebUtility.UrlDecode(state);
            try
            {
                //if (string.IsNullOrEmpty(code))//用户不同意授权
                //{
                //    return Redirect(url);
                //}
                openid = await GetOpenId(code, state);
                if (!string.IsNullOrEmpty(cookiename))
                {
                    SiteCommon.SetCookie(cookiename, openid);
                }
                if (!string.IsNullOrWhiteSpace(url))
                {
                    var tempArr = url.Split('?');
                    if (tempArr != null && tempArr.Length > 1)
                    {
                        var tempQuery = tempArr[1].Split('=');
                        if (tempQuery != null && tempQuery.Length > 1 && tempQuery[0] == "wx_auth_params")
                        {
                            string query = string.Empty;
                            Dictionary<string, string> dic = Newtonsoft.Json.JsonConvert.DeserializeObject<Dictionary<string, string>>(tempQuery[1]);
                            foreach (var item in dic)
                            {
                                query += "&" + item.Key + "=" + item.Value;
                            }
                            string resultUrl = $"{tempArr[0]}?{query.TrimStart('&')}";
                            return Redirect(resultUrl);
                        }
                    }
                }

                if (!string.IsNullOrWhiteSpace(url))
                {
                    return Redirect(url);
                }
                else
                {
                    // 强制重定向
                    var newRequestUri = $"{BasicWebConfig.SiteDomain_Home}500.html";
                    return Redirect(newRequestUri);
                }
            }
            catch
            {
                if (!string.IsNullOrWhiteSpace(url))
                {
                    return Redirect(url);
                }
                else
                {
                    // 强制重定向
                    var newRequestUri = $"{BasicWebConfig.SiteDomain_Home}500.html";
                    return Redirect(newRequestUri);
                }
            }
        }


        [NonAction]
        private async Task<string> GetOpenId(string code, string state)
        {
            var wxApp = DictionaryUtil.GetWXApp(false);
            var url = $"https://api.weixin.qq.com/sns/oauth2/access_token?appid={wxApp.Item1}&secret={wxApp.Item2}&code={code}&grant_type=authorization_code";

            try
            {
                HttpClient _client = new HttpClient();
                _client.Timeout = TimeSpan.FromSeconds(3);
                var response = await _client.GetStringAsync(url);
                //if (WebConfig.IsNotifyParkTest == "Test")
                //{
                //    _client.Timeout = TimeSpan.FromSeconds(5);
                //}
                var obj = JObject.Parse(response);
                if (response.Contains("errmsg"))
                    throw new Exception(obj["errmsg"]?.ToString());
                return obj["openid"]?.ToString();
            }
            catch (Exception ex)
            {
                SiteCommon.SetCookie("invaild", $"invaild oprate({ex.Message})");
                return $"invaild oprate({ex.Message})";
            }
        }

        [WXOCheck(Order = 5)]
        public async Task<ActionResult> FWSIdentity(string formurl)
        {
            ViewBag.url = formurl;
            return View();
        }


    }
}