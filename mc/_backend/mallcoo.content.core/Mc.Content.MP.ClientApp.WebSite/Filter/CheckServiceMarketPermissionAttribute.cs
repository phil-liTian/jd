using Mc.Content.MP.WebSite.Controllers;
using Mc.Content.MP.WebSite.Util;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Newtonsoft.Json;
using Org.BouncyCastle.Asn1.Ocsp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Web;

namespace Mc.Content.MP.WebSite.Filters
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
                            case ServiceMarketPermissionList.Plugin_Survey: filterContext.Result = new RedirectResult("~/survey/survey/nopermission/?mallID=" + mallId + "&groupID=7"); break;

                            case ServiceMarketPermissionList.Plugin_CMManager: filterContext.Result = new RedirectResult("~/CM/Manager/AppStoreIntroduce?mallID=" + mallId + "&groupID=6"); break;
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
                        errorMessage.Add(result.Code == 0 && !String.IsNullOrWhiteSpace(result.Message) ? result.Message : result.Data.StatusDesc);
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