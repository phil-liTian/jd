
using Mc.Content.MG.ClientApp.WebSite.Util;
using Mc.MPUserIdentity.AuthService.Client;
using Mc.MPUserIdentity.AuthService.Client.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AspNetCore.Mvc;

using Mc.MPUserIdentity.AuthService.Client.Auth;
using Mallcoo.AspNetCore.MP;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Http;

namespace Mc.Content.MG.ClientApp.WebSite.Filters
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
    public class CheckLoginWebApiAttribute : CheckLoginBaseAttribute
    {
        /// <summary>
        /// 
        /// </summary>
        public bool EnableAuthorization { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="callbackUrl"></param>
        /// <param name="enableAuthorization"></param>
        public CheckLoginWebApiAttribute(bool enableAuthorization = false)
        {
            this.EnableAuthorization = enableAuthorization;
        }


        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            //验证用户登录状态
            bool isLogin = WebSiteAuth.IsLogin();


            if (!isLogin)
            {
                GetLoginRedirect();
            }
            else if (EnableAuthorization)
            {
                //ActionExecutingContext

                var authorize = filterContext.Controller as IAuthorize;
                if (authorize != null)
                {
                    var request = filterContext.HttpContext.Request;
                    var query = QueryString(request.QueryString.ToString());

                    // Mc.MPUserIdentity.AuthService.Client.Mvc
                  

                  Authorizer.Init(authorize, GetValue(query, "mallid"), GetValue(query, "shopid"), (o =>
                    {
                           GetLoginRedirect();
                    }), filterContext);
                }
            }

            base.OnActionExecuting(filterContext);
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="filterContext"></param>
        /// <returns></returns>
        private JsonResult GetLoginRedirect()
        {
            return new JsonResult( new
            {
                Code = (int)Mc.MPUserIdentity.Code.CodeEnum.UserTokenError,
                Message = "MustLogin"
            });
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="dict"></param>
        /// <param name="key"></param>
        /// <returns></returns>
        private T GetValue<T>(Dictionary<string, T> dict, string key)
        {
            if (dict.ContainsKey(key))
            {
                return dict[key];
            }
            else
            {
                return default(T);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        private Dictionary<string, string> QueryString(string query)
        {
            if (query.StartsWith("?"))
            {
                query = query.Substring(1);
            }
            var res = new Dictionary<string, string>();
            if (!string.IsNullOrWhiteSpace(query))
            {
                var temp = query.Split('&');
                foreach (var kv in temp)
                {
                    var temp2 = kv.Split('=');
                    if (temp2.Length > 1)
                    {
                        res.Add(temp2[0].ToLower(), temp2[1]);
                    }
                }
            }

            return res;
        }
    }
}