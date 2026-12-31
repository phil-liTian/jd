using Mallcoo.Pos.MP.ContractModel;
using Mc.Content.Code;
using Mc.Content.MG.ClientApp.WebSite.Controllers;
using Mc.Content.MG.ClientApp.WebSite.Util;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Mc.Content.MG.ClientApp.WebSite.Filters
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = true, AllowMultiple = false)]
    public class APICheckServiceMarketPermissionAttribute : ActionFilterAttribute
    { 
        private string[] PermissionKeys { get; set; }

        public APICheckServiceMarketPermissionAttribute(params string[] permissionKeys)
        {
             
            this.PermissionKeys = permissionKeys;
        }
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        { 
            if (string.IsNullOrWhiteSpace(WebConfig.SiteDomain_ServiceMarketService))
                 return;
            var baseCtrl = filterContext.Controller as BaseController;
            if (baseCtrl != null)
            {
                var serialNoList = new List<string>();
                //获取所有的权限         
                foreach (var permission in PermissionKeys)
                {
                    var serialNo = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[permission];
                    if (!string.IsNullOrWhiteSpace(serialNo))
                    {
                        serialNoList.Add(serialNo);
                    }
                }
                var hasPermission = false;
                var errorMessage = new List<string>();

                //判断是否有其中一个权限              
                if (serialNoList.Any())
                {
                    foreach (var serialNo in serialNoList)
                    {
                        var result = Mc.AppStore.Client.APIClient.GetInstance.IsMallPluginGranted(
                            new AppStore.ClientApp.Service.ContractModel.MallPluginIsGrantedRequest
                            {
                                MallID = baseCtrl.Identity.MallID,
                                SerialNo = serialNo
                            });
                        if (result.Code == 1 && result.Data.IsGranted)
                        {
                            hasPermission = true;
                            break;
                        }
                        else
                        {
                            errorMessage.Add(result.Code == 0 ? result.Message : result.Data.StatusDesc);
                        }
                    }
                }
                else
                {
                    hasPermission = true;
                }
                var message = errorMessage.Any() ? errorMessage.First() : "权限访问异常";
              

                if (!hasPermission)
                {
                    if ("XMLHttpRequest".Equals(filterContext.HttpContext.Request.Headers["X-Requested-With"]))
                    {
                        filterContext.Result = new JsonResult(new MPResponse() { Code = MPCode.Fail, Message = message })
                        {
                            ContentType = "application/json; charset=utf-8"
                        };
                    }
                    return;
                }
            }
            base.OnActionExecuting(filterContext);
        }
    }
}