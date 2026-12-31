using Mallcoo.AspNetCore.MP;
using Mc.ClientUser.MP.WebSite.Controllers;
using Mc.ClientUser.MP.WebSite.Extensions;
using Mc.ClientUser.MP.WebSite.Util;
using Mc.ClientUser.Repository;
using Mc.MessageCenter.Protocol.Std;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using MongoDB.Repository;
using Newtonsoft.Json;
using RabbitMQ.Client.Framing.Impl;

namespace Mc.ClientUser.MP.WebSite.Filters
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
    public class MallPermissionAttribute : ActionFilterAttribute
    {
        public string RedirectType { get; set; }
        public MallPermissionAttribute()
        {
            Order = 16;
        }
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var mallID = filterContext.HttpContext.Request.TryGetValue("mallID");
            var groupID = filterContext.HttpContext.Request.TryGetValue("groupID");
            long mid = 0;
            bool b = long.TryParse(mallID, out mid);
            if (string.IsNullOrEmpty(mallID) || mid == 0 || !b)
            {
                EndRequest(filterContext, "请指定商场", mallID, groupID);
            }
            else
            {
                var control = filterContext.Controller as BaseController;
                if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(mid, control.Identity.CMSUser))
                {
                    //filterContext.Result = Util.CommonBLL.GotoError(1, "登录超时或没有此权限", mallID, groupID);
                    EndRequest(filterContext, "登录超时或没有此权限", mallID, groupID);
                }
            }

            base.OnActionExecuting(filterContext);
        }

        private void EndRequest(ActionExecutingContext filterContext,string PermissionMsg,string mallID,string groupID) {
            if (filterContext.HttpContext.Request.IsAjaxRequest() || string.Equals(RedirectType, "json", StringComparison.InvariantCultureIgnoreCase))
            {
                System.Web.HttpContext.Current.Response.ContentType = "application/json";
                System.Web.HttpContext.Current.Response.Write(JsonConvert.SerializeObject(new { success = false, e = PermissionMsg }));
                System.Web.HttpContext.Current.Response.End();
                filterContext.Result = new EmptyResult();
            }
            else
            {
                filterContext.Result = Util.CommonBLL.GotoError(1, PermissionMsg, mallID, groupID);
            }
        }
    }
}