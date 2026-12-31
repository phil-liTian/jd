using Mc.MemberPro.MP.WebSite.Controllers;
using Mc.MPUserIdentity.AuthService.Client;
using Mc.MemberPro.MP.WebSite.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;

namespace Mc.MemberPro.MP.WebSite.Filters
{
    /// <summary>
    /// 基本过滤器
    /// </summary>
    [AttributeUsage(AttributeTargets.Class, Inherited = true, AllowMultiple = false)]
    public class BasicAttribute : ActionFilterAttribute
    {
        public BasicAttribute()
        {
            Order = 11;
        }

        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var control = filterContext.Controller as Controller;
            var ViewBag = control.ViewBag;

            var baseControl = filterContext.Controller as BaseController;

            //获取登录用户
            ViewBag.user = baseControl.CurrentUser = WebSiteAuth.GetLoginUser();

            //判断是否第三方CRM
            bool isThirdCRM = true;
            try
            {
                var result = ClientUser.Service.Client.APIClient.GetInstance.GetMallCardSetting(new ClientUser.Service.ContractModel.MallCardSettingGetRequest()
                {
                    MallID = baseControl.MallID,
                    Header = new Raven.Rpc.IContractModel.Header() { Token = "tom" }
                });
                if (result != null && result.Code == 1 && result.Data.IsThirdCRM == false)
                {
                    isThirdCRM = false;
                }
            }
            catch { }
            ViewBag.isThirdCRM = isThirdCRM;

            base.OnActionExecuting(filterContext);

            //转销控 2021.11.10
            //if(baseControl.MallID>0 &&filterContext.Controller.ControllerContext.RouteData.GetRequiredString("Controller")!="Home")
            //    CheckPluginGrantedPermission(filterContext);
        }

        public void CheckPluginGrantedPermission(ActionExecutingContext filterContext)
        {
            var request = filterContext.HttpContext.Request;
            var response = filterContext.HttpContext.Response;
            var control = filterContext.Controller as Controller;
            var ViewBag = control.ViewBag;


            var baseControl = filterContext.Controller as BaseController;

            #region 登录验证
            try
            {
                var isHasPer = Mc.AppStore.Client.APIClient.GetInstance.IsMallPluginGranted(new AppStore.ClientApp.Service.ContractModel.MallPluginIsGrantedRequest()
                {

                    MallID = baseControl.MallID,
                    SerialNo = WebConfig.PluginNo
                });

                if (!(isHasPer.Code == 1 && isHasPer.Data != null && isHasPer.Data.IsGranted))
                {
                    int IsGrantedStatus = isHasPer.Data != null ? isHasPer.Data.Status : 1;

                    filterContext.Result = baseControl.RedirectError(baseControl.MallID, IsGrantedStatus);
                }
            }
            catch (Exception ex)
            {
                filterContext.Result = baseControl.RedirectError(baseControl.MallID, 1);
            }
            #endregion

            base.OnActionExecuting(filterContext);
        }
    }
}