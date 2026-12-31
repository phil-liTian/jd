using Mallcoo.AspNetCore.Mvc.Extensions;
using Mc.OpenPlatform.ClientApp.WebSite.Core;
using Mc.Web.Util;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Web;

namespace Mc.OpenPlatform.ClientApp.WebSite.Areas.User.Controllers.V1
{
    /// <summary>
    /// 基础控制器
    /// </summary>
    public class BaseController : Controller
    {
        #region 初始化

        /// <summary>
        /// 商场ID
        /// </summary>
        public long _MallID { get; set; }

        /// <summary>
        /// 轻应用Token
        /// </summary>
        public string _Token_Lapp { get; set; }

        /// <summary>
        /// 数据来源
        /// </summary>
        public Mc.Mall.Enum.DataSource DataSource { get; private set; }

        /// <summary>
        /// 日志服务
        /// </summary>
        private static APILogService logService = new APILogService();

        #endregion

        /// <summary>
        /// 请求进入时触发的事件
        /// </summary>
        /// <param name="filterContext"></param>
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            //获取存储在cookie中的用户token
            _Token_Lapp = filterContext.HttpContext.Request.Cookies.Get(WebConfig.Cookie_MP_Lapp_TokenName);
            if (!string.IsNullOrEmpty(_Token_Lapp))
            {
                _Token_Lapp = HttpUtility.UrlDecode(_Token_Lapp);
            }

            var mid = filterContext.HttpContext.GetCookie(WebConfig.Cookie_MP_Lapp_MallID);
            if (!string.IsNullOrEmpty(mid))
            {
                _MallID = Convert.ToInt64(mid);
            }

            #region 获取数据来源

            Mc.Mall.Enum.DataSource dataSource = Mc.Mall.Enum.DataSource.Web;
            var _type = filterContext.HttpContext.Request.Query["_type"];
            if (!string.IsNullOrEmpty(_type) && System.Enum.TryParse<Mc.Mall.Enum.DataSource>(_type, true, out dataSource))
            {
                DataSource = dataSource;
            }
            else
            {
                DataSource = Request.IsFromMp() ? Mc.Mall.Enum.DataSource.Weixin : Mc.Mall.Enum.DataSource.Web;
            }

            #endregion

            base.OnActionExecuting(filterContext);
        }

        #region 获取Lapp登录地址(用户基础信息授权页面)

        /// <summary>
        /// 获取Lapp登录地址(用户基础信息授权页面)
        /// </summary>
        /// <param name="MallID">商场ID</param>
        /// <param name="CallbackUrl">回调地址</param>
        /// <returns></returns>
        public string GetLappLoginUrl_BaseInfo_V1(long MallID, string AppID, string CallbackUrl)
        {
            AppID = HttpUtility.UrlEncode(AppID, System.Text.Encoding.UTF8);
            return string.Format("{0}{1}/Identity/MobileUser/?_ops_id=1&_ops_data={2}&CallbackUrl={3}", WebConfig.Site_MP_UserCenter, MallID, AppID, HttpUtility.UrlEncode(CallbackUrl));
        }

        public string GetLappLoginUrl_BaseInfo_H5InApplets(long MallID, string AppID, string CallbackUrl, int isGoSuccessPage = 0)
        {
            //应前端的需求，需要对CallBackUrl进行改造，方便前端去跳转20220615 by wulefu
            var callbackUrl = string.Format("/pages/identity/identity?isGoSuccessPage={1}&redirectUrl={0}", HttpUtility.UrlEncode(CallbackUrl), isGoSuccessPage);
            AppID = HttpUtility.UrlEncode(AppID, System.Text.Encoding.UTF8);
            return string.Format("{0}{1}/MP/AcceptWeiXinOpenID?_ops_id=1&_ops_data={2}&CallbackUrl={3}", WebConfig.Site_MP_UserCenter, MallID, AppID, HttpUtility.UrlEncode(callbackUrl));
        }

        #endregion

        #region 获取Lapp登录后重定向URL(用户基础信息授权页面)

        /// <summary>
        /// 获取Lapp登录后重定向URL(用户基础信息授权页面)
        /// </summary>
        /// <param name="AppID">应用ID（由猫酷统一提供）</param>
        /// <param name="PublicKey">公钥（由猫酷统一提供）</param>
        /// <param name="CallbackUrl">回调地址（一定要进行URL编码）</param>
        /// <param name="TraceID">追踪ID【请求进入时生成的日志ID】</param>
        /// <returns></returns>
        public string GetLappLoginCallbackUrl_BaseInfo_V1(string AppID, string PublicKey, string CallbackUrl, string TraceID)
        {
            return WebConfig.Site_MP_OAuth + "User/V1/OAuth/BaseInfo/?AppID=" + HttpUtility.UrlEncode(AppID) + "&PublicKey=" + HttpUtility.UrlEncode(PublicKey) + "&CallbackUrl=" + HttpUtility.UrlEncode(CallbackUrl) + "&TraceID=" + HttpUtility.UrlEncode(TraceID);
        }

        #endregion

        #region 获取Lapp登录后重定向URL(小程序嵌H5授权页面)

        /// <summary>
        /// 获取Lapp登录后重定向URL(用户基础信息授权页面)
        /// </summary>
        /// <param name="AppID">应用ID（由猫酷统一提供）</param>
        /// <param name="PublicKey">公钥（由猫酷统一提供）</param>
        /// <param name="CallbackUrl">回调地址（一定要进行URL编码）</param>
        /// <param name="TraceID">追踪ID【请求进入时生成的日志ID】</param>
        /// <returns></returns>
        public string GetLappLoginCallbackUrl_LiteAppBaseInfo_V1(string AppID, string PublicKey, string CallbackUrl, string TraceID)
        {
            return WebConfig.Site_MP_OAuth + "User/V1/OAuth/LiteAppBaseInfo/?AppID=" + HttpUtility.UrlEncode(AppID) + "&PublicKey=" + HttpUtility.UrlEncode(PublicKey) + "&CallbackUrl=" + HttpUtility.UrlEncode(CallbackUrl) + "&TraceID=" + HttpUtility.UrlEncode(TraceID);
        }

        #endregion

        #region 获取Lapp登录地址(用户会员卡信息授权页面)

        /// <summary>
        /// 获取Lapp登录地址(用户会员卡信息授权页面)
        /// </summary>
        /// <param name="MallID">商场ID</param>
        /// <param name="CallbackUrl">回调地址</param>
        /// <returns></returns>
        public string GetLappLoginUrl_CardInfo_V1(long MallID, string AppID, string CallbackUrl)
        {
            AppID = HttpUtility.UrlEncode(AppID, System.Text.Encoding.UTF8);
            return string.Format("{0}{1}/Identity/MemberUser/?_ops_id=1&_ops_data={2}&CallbackUrl={3}", WebConfig.Site_MP_UserCenter, MallID, AppID, HttpUtility.UrlEncode(CallbackUrl));
        }

        #endregion

        #region 获取Lapp登录后重定向URL(用户会员卡信息授权页面)

        /// <summary>
        /// 获取Lapp登录后重定向URL(用户会员卡信息授权页面)
        /// </summary>
        /// <param name="AppID">应用ID（由猫酷统一提供）</param>
        /// <param name="PublicKey">公钥（由猫酷统一提供）</param>
        /// <param name="CallbackUrl">回调地址（一定要进行URL编码）</param>
        /// <param name="TraceID">追踪ID【请求进入时生成的日志ID】</param>
        /// <returns></returns>
        public string GetLappLoginCallbackUrl_CardInfo_V1(string AppID, string PublicKey, string CallbackUrl, string TraceID)
        {
            return WebConfig.Site_MP_OAuth + "User/V1/OAuth/CardInfo/?AppID=" + HttpUtility.UrlEncode(AppID) + "&PublicKey=" + HttpUtility.UrlEncode(PublicKey) + "&CallbackUrl=" + HttpUtility.UrlEncode(CallbackUrl)+ "&TraceID="+ HttpUtility.UrlEncode(TraceID);
        }

        #endregion

        #region 新增自定义日志

        /// <summary>
        /// 新增自定义日志
        /// </summary>
        /// <param name="APIName">接口名称</param>
        /// <param name="Context">[请求/返回/记录]内容</param>
        /// <param name="AppID">应用ID</param>
        /// <param name="PublicKey">公钥</param>
        /// <param name="TraceID">追踪ID【请求进入时生成的日志ID】</param>
        /// <returns></returns>
        public async Task<string> AddAPILog(string APIName, string Context, string AppID, string PublicKey,string TraceID)
        {
            //请求接口的域名            
            var host =Request.Headers.GetValue("REMOTE-HOST");
            var apiLog = new Entity.Log.APILog();
            apiLog.APIName = APIName;
            apiLog.Context = Context;
            apiLog.RequestHost = host;
            apiLog.AppID = AppID;
            apiLog.PublicKey = PublicKey;
            apiLog.TraceID = TraceID;
            await logService.AddAPILog(apiLog);
            return apiLog.ID;
        } 

        #endregion
    }
}