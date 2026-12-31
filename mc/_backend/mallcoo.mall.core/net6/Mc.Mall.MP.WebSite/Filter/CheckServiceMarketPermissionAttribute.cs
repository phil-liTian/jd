using Mc.Mall.MP.WebSite.Util;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using Mc.Mall.MP.WebSite.Controllers;

namespace Mc.Mall.MP.WebSite.Filters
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
                    if ("XMLHttpRequest".Equals(filterContext.HttpContext.Request.Headers["X-Requested-With"]))
                    {
                        filterContext.Result = new JsonResult(new
                        {
                            success = false,
                            e = permission.Item2
                        })
                        {
                            ContentType = "application/json; charset=utf-8"
                        };
                    }
                    else
                    {
                        switch (PermissionKeys[0])
                        {
                            case ServiceMarketPermissionList.Plugin_QueueUp: filterContext.Result = new RedirectResult("~/Restaurant/nopermission/?mallID=" + mallId + "&groupID=6&t=1&c=" + permission.Item3); break;
                            case ServiceMarketPermissionList.Plugin_Book: filterContext.Result = new RedirectResult("~/Restaurant/nopermission/?mallID=" + mallId + "&groupID=6&t=2&c=" + permission.Item3); break;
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
                var serialNo = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[permission.ToString()];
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
                        errorMessage.Add(result.Code == 0 ? result.Message : result.Data.StatusDesc);
                        code = result.Code;
                    }
                }
            }
            else
            {
                hasPermission = true;
            }

            var message = errorMessage.Any() ? errorMessage.First() : "权限访问异常";

            return new Tuple<bool, string, int>(hasPermission, message, code);
        }

    }
}