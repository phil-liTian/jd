using Mc.Invite.MP.WebSite;
using Mc.Invite.MP.WebSite.Controllers;
using Mc.Invite.MP.WebSite.Util;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Mc.OA.MP.WebSite.Filters
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = true, AllowMultiple = false)]
    public class CheckServiceMarketPermissionAttribute : ActionFilterAttribute
    {
        private ServiceMarketPermissionList[] PermissionKeys { get; set; }
        public CheckServiceMarketPermissionAttribute(params ServiceMarketPermissionList[] permissionKeys)
        {
            Order = 16;
            PermissionKeys = permissionKeys;
        }
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            if (string.IsNullOrWhiteSpace(WebConfig.Service_ServiceMarket))
                return;

            var baseCtrl = filterContext.Controller as BaseController;

            if (baseCtrl != null)
            {
                var mallId = baseCtrl.Identity.MallID > 0 ? baseCtrl.Identity.MallID : baseCtrl.Identity.CMSUser.MallIDList[0];
                var permission = IsHasPermission(mallId, PermissionKeys);

                if (!permission.Item1)
                {
                    if (filterContext.HttpContext.Request.IsAjaxRequest())
                    {
                        filterContext.Result = new JsonResult { Data = new { success = false, e = permission.Item2 }, JsonRequestBehavior = JsonRequestBehavior.AllowGet, ContentType = "application/json; charset=utf-8" };
                    }
                    else
                    {
                        var request = filterContext.HttpContext.Request;
                        var groupID = request.QueryString["groupID"];
                        switch (PermissionKeys[0])
                        {
                            case ServiceMarketPermissionList.PackageSpree: filterContext.Result = new RedirectResult("~/home/packagespree/?mallID=" + mallId+(string.IsNullOrEmpty(groupID)? "":"&groupID="+ groupID)); break;
                            case ServiceMarketPermissionList.InviteActivity: filterContext.Result = new RedirectResult("~/home/nopermission/?mallID=" + mallId + (string.IsNullOrEmpty(groupID) ? "" : "&groupID=" + groupID)); break;
                        }
                    }
                }

                base.OnActionExecuting(filterContext);
            }
        }

        public static Tuple<bool, string, int> IsHasPermission(long mallId, params ServiceMarketPermissionList[] permissionKeys)
        {
            if (string.IsNullOrWhiteSpace(WebConfig.Service_ServiceMarket))
                return new Tuple<bool, string, int>(true, null, 1);

            var serialNoList = new List<string>();
            //获取所有的权限
            foreach (var permission in permissionKeys)
            {
                var serialNo = System.Configuration.ConfigurationManager.AppSettings[permission.ToString()];
                if (!string.IsNullOrWhiteSpace(serialNo))
                {
                    serialNoList.Add(serialNo);
                }
            }

            var hasPermission = false;
            var errorMessage = new List<string>();
            var code = 0;

            //判断是否有其中一个权限
            if (serialNoList.Any())
            {
                foreach (var serialNo in serialNoList)
                {
                    var result = Mc.AppStore.Client.APIClient.GetInstance.IsMallPluginGranted(new AppStore.ClientApp.Service.ContractModel.MallPluginIsGrantedRequest { MallID = mallId, SerialNo = serialNo });
                    if (result.Code == 1 && result.Data.IsGranted)
                    {
                        hasPermission = true;
                        break;
                    }
                    else
                    {
                        errorMessage.Add(result.Code == 0 && !String.IsNullOrWhiteSpace(result.Message) ? result.Message : result.Data.StatusDesc);
                        code = result.Code;
                    }
                }
            }
            else
            {
                hasPermission = false;
            }

            var message = errorMessage.Any() ? errorMessage.First() : "权限访问异常";

            return new Tuple<bool, string, int>(hasPermission, message, code);
        }
    }
}