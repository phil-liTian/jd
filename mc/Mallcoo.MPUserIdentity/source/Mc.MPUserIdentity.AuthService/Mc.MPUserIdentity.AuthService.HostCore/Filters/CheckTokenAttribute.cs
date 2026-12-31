using Mc.MPUserIdentity.AuthService.HostCore.Controllers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http.Filters;

namespace Mc.MPUserIdentity.AuthService.HostCore.Filters
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = true, AllowMultiple = false)]
    public class CheckTokenAttribute : ActionFilterAttribute, IActionFilter
    {

        /// <summary>
        /// 构造函数
        /// </summary>
        public CheckTokenAttribute()
            : base()
        {

        }

        /// <summary>
        /// OnActionExecuting
        /// </summary>
        /// <param name="actionContext"></param>
        public override void OnActionExecuting(System.Web.Http.Controllers.HttpActionContext actionContext)
        {
            if (actionContext.ControllerContext.Controller is BaseApiController)
            {
                var controller = actionContext.ControllerContext.Controller as BaseApiController;                

                string querystring = actionContext.ControllerContext.Request.RequestUri.Query;
                string baseUrl = null;
                
                var dataDict = GetUrlParams(querystring, out baseUrl);
                string token = null;
                dataDict.TryGetValue("_token", out token);

                //if (System.Web.HttpContext.Current.User != null)
                //{
                //    token = System.Web.HttpContext.Current.User.Identity.Name;
                //}

                controller.Token = token;
            }

            base.OnActionExecuting(actionContext);
        }

        /// <summary>
        /// OnActionExecuted
        /// </summary>
        /// <param name="actionExecutedContext"></param>
        public override void OnActionExecuted(HttpActionExecutedContext actionExecutedContext)
        {
            base.OnActionExecuted(actionExecutedContext);
        }

        #region 获取Url参数
        /// <summary>
        /// 获取Url参数
        /// </summary>
        /// <param name="originUrl"></param>
        /// <param name="baseUrl"></param>
        /// <returns></returns>
        private IDictionary<string, string> GetUrlParams(string originUrl, out string baseUrl)
        {
            baseUrl = string.Empty;
            var paramsStr = string.Empty;
            if (originUrl.IndexOf("?") >= 0)
            {
                var temp = originUrl.Split('?');
                if (temp.Length > 1)
                {
                    paramsStr = temp[1];
                }
                baseUrl = temp[0];
            }
            else
            {
                baseUrl = originUrl;
            }

            var _data = new Dictionary<string, string>();
            string[] paramsArray;
            if (!string.IsNullOrWhiteSpace(paramsStr))
            {
                paramsArray = paramsStr.Split('&');
                for (var i = 0; i < paramsArray.Length; i++)
                {
                    var _temp = paramsArray[i].Split('=');
                    if (_temp.Length == 2)
                    {
                        _data[_temp[0]] = _temp[1];
                    }
                }
            }

            return _data;
        }
        #endregion
    }
}