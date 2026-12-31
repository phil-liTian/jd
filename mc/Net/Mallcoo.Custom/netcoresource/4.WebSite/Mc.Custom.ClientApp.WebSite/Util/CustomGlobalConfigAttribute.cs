using Mallcoo.AspNetCore.Mvc.Extensions;
using Mc.Common.Cache;
using Mc.Mall.ClientApp.Service.ContractModel;
using Mc.Mobile.WebSite.Util.Clients;
using Mc.Mobile.WebSite.Util.Controllers;
using Mc.Mobile.WebSite.Util;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Primitives;
using System.Net;
using Mc.Mall.Enum;

namespace Mc.Custom.ClientApp.WebSite.Util
{
    //
    // 摘要:
    //     全局配置
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = true, AllowMultiple = false)]
    public class CustomGlobalConfigAttribute : ActionFilterAttribute
    {
        private static char[] split = new char[1] { ',' };

        //
        // 摘要:
        //     忽略oute和url上的mid
        public bool IgnoreMallID { get; set; }

        //
        // 摘要:
        //     微信中是否自动生成用户
        public bool IsWXCreateUser { get; set; }

        //
        // 摘要:
        //     构造函数
        //
        // 参数:
        //   order:
        //
        //   ignoreMallID:
        //     忽略oute和url上的mid
        //
        //   isWXCreateUser:
        //     微信中是否自动生成用户
        public CustomGlobalConfigAttribute(int order = 2, bool ignoreMallID = false, bool isWXCreateUser = true)
        {
            base.Order = order;
            IgnoreMallID = ignoreMallID;
            IsWXCreateUser = isWXCreateUser;
        }

        //
        // 参数:
        //   filterContext:
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            if (filterContext.Controller is BasicController)
            {
                HttpRequest request = filterContext.HttpContext.Request;
                DataSource result = DataSource.Web;
                string value = request.GetValue("_type");
                if (request.IsFromWeiXin())
                {
                    result = DataSource.Weixin;
                }
                else if (request.IsFromAli())
                {
                    result = DataSource.AliPay;
                }
                else if (request.IsFromWeiXinApple())
                {
                    result = DataSource.MiniWeixin;
                }
                else if (!Enum.TryParse<DataSource>(value, out result))
                {
                    result = DataSource.Web;
                }

                HttpContextData.DataSource = result;
                if (!IgnoreMallID)
                {
                    string text = null;
                    text = ((!filterContext.RouteData.Values.ContainsKey("mid")) ? ((string)request.Query["_mid"]) : filterContext.RouteData.Values["mid"]!.ToString());
                    long result2 = 0L;
                    if (!string.IsNullOrWhiteSpace(text))
                    {
                        long.TryParse(text, out result2);
                    }

                    if (result2 > 0)
                    {
                        bool flag = false;
                        HttpContextData.MallID = result2;
                        HttpContextData.OpenID = request.HttpContext.GetCookie("_wx_authid");
                        string cookie = request.HttpContext.GetCookie("_mid");
                        string value2 = null;
                        string text2 = CommonCache.Instance.Get(result2, CommonCache.CommonCacheEnum.ProjectID);
                        if (text2 != null)
                        {
                            value2 = text2;
                        }
                        else
                        {
                            GetProjectConfigResponse projectConfig = HomeApiClient.GetInstance.GetProjectConfig(result2);
                            if (projectConfig.Code == 1 && projectConfig.Data.ProjectConfigID > 0)
                            {
                                value2 = projectConfig.Data.ProjectConfigID.ToString();
                                CommonCache.Instance.Set(result2, CommonCache.CommonCacheEnum.ProjectID, value2);
                            }
                        }

                        List<long> list = new List<long>();
                        if (!string.IsNullOrWhiteSpace(value2))
                        {
                            string text3 = CommonCache.Instance.Get(Convert.ToInt32(value2), CommonCache.CommonCacheEnum.GetMidListByProjectConfig);
                            if (text3 != null)
                            {
                                List<string> list2 = new List<string>(text3.Split(new string[1] { "," }, StringSplitOptions.RemoveEmptyEntries));
                                foreach (string item in list2)
                                {
                                    if (!string.IsNullOrWhiteSpace(item))
                                    {
                                        list.Add(Convert.ToInt64(item));
                                    }
                                }
                            }
                            else
                            {
                                GetProjectConfigResponse projectConfig2 = HomeApiClient.GetInstance.GetProjectConfig(result2);
                                if (projectConfig2.Code == 1 && projectConfig2.Data.MallIDList.Count > 0)
                                {
                                    list = projectConfig2.Data.MallIDList;
                                    string text4 = null;
                                    foreach (long mallID in projectConfig2.Data.MallIDList)
                                    {
                                        text4 = text4 + mallID + ",";
                                    }

                                    CommonCache.Instance.Set(Convert.ToInt32(value2), CommonCache.CommonCacheEnum.GetMidListByProjectConfig, text4);
                                }
                            }
                        }

                        if (list != null && list.Count > 1)
                        {
                            HttpContextData.IsProjectConfig = true;
                        }

                        if (!string.IsNullOrWhiteSpace(cookie) && Convert.ToInt32(cookie) != result2)
                        {
                            flag = true;
                            if (request.IsFromWeiXin() && Mc.Util.Version.IsSPMall(result2) && !HttpContextData.IsProjectConfig)
                            {
                                request.HttpContext.DeleteCookies();
                                string url = request.GetAbsoluteUri();
                                if (IsWXCreateUser)
                                {
                                    url = SiteCommon.GetAcceptWeiXinOpenIDUrl(result2);
                                }

                                filterContext.Result = new RedirectResult(url);
                                return;
                            }

                            if (HttpContextData.IsProjectConfig)
                            {
                                HttpContextData.OpenID = "";
                                request.HttpContext.DeleteCookie("_wx_authid");
                                if (list.Contains(Convert.ToInt32(cookie)))
                                {
                                    flag = false;
                                }

                                if (request.IsFromAli())
                                {
                                    flag = true;
                                }
                            }
                        }

                        if (flag)
                        {
                            request.HttpContext.DeleteCookies();
                            string relativeUri = request.GetRelativeUri();
                            relativeUri = SiteCommon.AddUrlParams(relativeUri, new Dictionary<string, string> { ["__r"] = new Random().Next(1, 1000).ToString() });
                            filterContext.Result = new RedirectResult(relativeUri);
                            return;
                        }

                        HttpContext httpContext = request.HttpContext;
                        string value3 = result2.ToString();
                        string cookieCommonDomain = BasicWebConfig.CookieCommonDomain;
                        httpContext.SetCookie("_mid", value3, null, cookieCommonDomain);
                    }
                    else if (filterContext.Controller is BasicController)
                    {
                        BasicController basicController = filterContext.Controller as BasicController;
                        filterContext.Result = basicController.RedirectError();
                        return;
                    }
                }

                StringValues stringValues = request.Query["_token"];
                if (!string.IsNullOrWhiteSpace((string)stringValues))
                {
                    HttpContextData.Token = WebUtility.UrlDecode((string)stringValues);
                }
                else
                {
                    HttpContextData.Token = request.GetCookie("_token");
                }
            }

            base.OnActionExecuting(filterContext);
        }

        //
        // 参数:
        //   filterContext:
        public override void OnResultExecuting(ResultExecutingContext filterContext)
        {
            HttpRequest request = filterContext.HttpContext.Request;
            HttpResponse response = filterContext.HttpContext.Response;
            if (request.Host.Host.EndsWith(BasicWebConfig.AcceptHost) && !response.Headers.ContainsKey("Access-Control-Allow-Origin"))
            {
                response.Headers.Add("Access-Control-Allow-Origin", "*");
                response.Headers.Add("Access-Control-Allow-Headers", "Content-Type,Accept");
                response.Headers.Add("Access-Control-Allow-Methods", "GET,PUT,POST,DELETE,OPTIONS");
            }

            base.OnResultExecuting(filterContext);
        }
    }
}
