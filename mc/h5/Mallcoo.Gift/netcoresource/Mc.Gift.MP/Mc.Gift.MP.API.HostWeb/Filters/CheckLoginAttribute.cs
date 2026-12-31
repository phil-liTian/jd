using Mallcoo.AspNetCore.MP;
using Mc.Gift.MP.API.HostWeb.Controller;
using Mc.Gift.MP.Service;
using Mc.MPUserIdentity.AuthService.Client.Mvc;
using Microsoft.AspNetCore.Http.Extensions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Newtonsoft.Json;
using System.Reflection;

namespace Mc.Gift.MP.API.HostWeb.Filters
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
    public class CheckLoginAttribute : CheckTokenAttribute
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="order"></param>
        public CheckLoginAttribute(int order = 10)
            : base(true, order)
        {
        }

        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            if (filterContext.ActionDescriptor is Microsoft.AspNetCore.Mvc.Controllers.ControllerActionDescriptor MethodInfo)
            {
                if (MethodInfo.MethodInfo.CustomAttributes.Count(x => x.AttributeType == typeof(NoAuthAttribute)) > 0)
                {
                    return;
                }
            }
            var control = filterContext.Controller as BaseController;
            if (filterContext.HttpContext.Request.ContentType != null && filterContext.HttpContext.Request.ContentType.Contains("multipart/form-data"))
            {
                var loginUser = Mc.MPUserIdentity.AuthService.Client.WebSiteAuth.GetLoginUser();
                control.Identity = new Mc.MPUserIdentity.AuthService.Client.Auth.IdentityContext
                {
                    CMSUser = loginUser
                };
            }
            else
            {
                base.OnActionExecuting(filterContext);
            }
            if (control == null || control.Identity == null || control.Identity.CMSUser == null)
            {
                // 未登录
                var response = filterContext.HttpContext.Response;
                response.ContentType = "application/json; charset=utf-8";
                var bytes = System.Text.Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(new { m = 1001, e = "请登录", d = "" }));
                response.Body.Write(bytes, 0, bytes.Length);
                response.Body.Flush();
                filterContext.Result = new EmptyResult();
                return;
            }
            var controlType = filterContext.Controller.GetType();
            //endregion
            if (controlType.IsSubclassOf(typeof(BaseController)))
            {
                foreach (var field in controlType.GetFields(BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance))
                {
                    if (field.FieldType.IsSubclassOf(typeof(BaseService)))
                    {
                        if (control != null && control.Identity != null && control.Identity.CMSUser != null)
                        {
                            var service = field.GetValue(filterContext.Controller) as BaseService;
                            if (service != null)
                            {
                                service.CurrentUser = new BaseService.User()
                                {
                                    UserId = control.Identity.CMSUser.ID,
                                    UserName = control.Identity.CMSUser.Name,
                                    MallName = control.Identity.CMSUser.MallName,
                                    NickName = control.Identity.CMSUser.NickName,
                                    RealName = control.Identity.CMSUser.RealName,
                                    Mobile = control.Identity.CMSUser.Mobile,
                                    Company = control.Identity.CMSUser.Company,
                                    IdentityType = (int)control.Identity.CMSUser.IdentityType,
                                    Email = control.Identity.CMSUser.Email,
                                    AuthType = control.Identity.CMSUser.AuthType,
                                    MallIDList = control.Identity.CMSUser.MallIDList,
                                    ShopID = control.Identity.ShopID,
                                    ShopName = control.Identity.ShopName
                                };
                            }

                        }
                    }

                }
            }
        }
    }
}
