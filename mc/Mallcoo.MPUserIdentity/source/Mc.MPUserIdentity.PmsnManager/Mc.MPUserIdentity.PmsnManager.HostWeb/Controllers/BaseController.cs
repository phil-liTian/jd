using Mc.MPUserIdentity.AuthService.Client;
using Mc.MPUserIdentity.ContractModel;
using Mc.MPUserIdentity.Entity;
using Mc.MPUserIdentity.Enum;
using Mc.MPUserIdentity.PmsnManager.HostWeb.Core;
using Mc.MPUserIdentity.PmsnManager.HostWeb.Filters;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Mc.MPUserIdentity.AuthService.Client.Auth;
using Mc.MPUserIdentity.PmsnManager.HostWeb.Util;

namespace Mc.MPUserIdentity.PmsnManager.HostWeb.Controllers
{
    /// <summary>
    /// BaseController 登录后Controller基类
    /// </summary>
    [CheckLogin]
    [Basic]
    public class BaseController : Controller, AuthService.Client.Auth.IAuthorize
    {

        /// <summary>
        /// 序列化设置
        /// </summary>
        protected static readonly JsonSerializerSettings settings = new JsonSerializerSettings()
        {
            NullValueHandling = NullValueHandling.Ignore
        };

        /// <summary>
        /// 返回JsonResult
        /// </summary>
        /// <param name="data"></param>
        /// <param name="behavior"></param>
        /// <returns></returns>
        protected JsonResult JsonResult(object data, JsonRequestBehavior behavior = JsonRequestBehavior.AllowGet)
        {
            return Json(data, behavior);
        }

        /// <summary>
        /// 当前登录用户
        /// </summary>
        /// <returns></returns>
        public CMSUserSModel currentUser
        {
            get
            {
                return Identity.CMSUser;
            }
        }

        ///// <summary>
        ///// 商家ID
        ///// </summary>
        //public long ShopID { get; set; }

        ///// <summary>
        ///// 商户名称
        ///// </summary>
        //public string ShopName { get; set; }

        ///// <summary>
        ///// 商场ID
        ///// </summary>
        //public long MallID { get; set; }

        ///// <summary>
        ///// 商场名称
        ///// </summary>
        //public string MallName { get; set; }

        ///// <summary>
        ///// 是否商场用户
        ///// </summary>
        //public bool IsMallUser { get; set; }

        ///// <summary>
        ///// 是否商家用户
        ///// </summary>
        //public bool IsShopUser { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public IdentityContext Identity { get; set; }

        /// <summary>
        /// 异常页面
        /// </summary>
        /// <returns></returns>
        public ActionResult RedirectError()
        {
            return Redirect("/Other/IndexError");
        }

        /// <summary>
        /// 跳转到首页
        /// </summary>
        /// <returns></returns>
        public RedirectResult RedirectHomeIndex()
        {
            //var callbackUrl = WebConfig.LoginUrl + "?callbackUrl=" + HttpUtility.UrlEncode(WebConfig.SiteDomain + "Home/Index");
            var callbackUrl = WebConfig.SiteDomain;
            return Redirect(callbackUrl);
        }

        /// <summary>
        /// 跳转到登录地址
        /// </summary>
        /// <returns></returns>
        public RedirectResult RedirectLogin()
        {
            var callbackUrl = WebConfig.LoginUrl + "?callbackUrl=" + HttpUtility.UrlEncode(WebConfig.SiteDomain + Request.RawUrl.Substring(1));
            return Redirect(callbackUrl);
        }

        /// <summary>
        /// 跳转到授权地址
        /// </summary>
        /// <returns></returns>
        public RedirectResult RedirectAccept()
        {
            var callbackUrl = WebConfig.LoginUrl + "?callbackUrl=" + HttpUtility.UrlEncode(WebConfig.SiteDomain + Request.RawUrl.Substring(1));
            return Redirect(callbackUrl);
        }


        /// <summary>
        /// 判断当前用户是否有权限操作相应商场
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public bool CheckMallPermission(long? mallID)
        {
            var flag = false;

            if (mallID.HasValue)
            {
                flag = currentUser.IdentityType == CMSUserType.InnerUser
                    || currentUser.MallIDList.Contains(mallID.Value);
            }

            return flag;
        }

        //需要修改
        /// <summary>
        /// 判断当前用户是否有权限操作相应商家
        /// </summary>
        /// <param name="shopID">商户id</param>
        public bool CheckShopPermission(long? shopID)
        {
            var flag = true;

            if (shopID.HasValue)
            {
                flag = currentUser.IdentityType == CMSUserType.InnerUser
                    || currentUser.ShopIDList.Contains(shopID.Value)
                    //|| ((currentUser.IdentityType == CMSUserType.MallUser || currentUser.IdentityType == CMSUserType.GroupMallUser) && currentUser.MallIDList.Contains(MallShopClient.GetShopCompact(shopID.Value).MallID));
                    || ((currentUser.IdentityType == CMSUserType.MallUser || currentUser.IdentityType == CMSUserType.GroupMallUser));
            }

            return flag;
        }

        /// <summary>
        /// 判断当前用户是否有权限操作相应用户
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        protected bool CheckCMSUserPermission(CMSUser user)
        {
            var flag = false;

            if (currentUser.IdentityType == CMSUserType.InnerUser)
                flag = true;
            else
            {
                if (!flag)
                {
                    foreach (var shopID in user.ShopIDList)
                    {
                        var mallID2 = new Mc.MPUserIdentity.Business.SPMallBiz().GetShopByID(shopID);// ShopBLL.GetMallIDByShopID(shopID);
                        if (mallID2 != null)
                        {
                            if (currentUser.MallIDList.Contains(mallID2.MallID))
                            {
                                flag = true;
                                break;
                            }
                        }
                    }
                }

                if (!flag)
                {
                    foreach (var shopID in user.ShopIDList)
                    {
                        foreach (var shopID1 in currentUser.ShopIDList)
                        {
                            if (shopID == shopID1)
                            {
                                flag = true;
                                break;
                            }
                        }
                    }
                }

                if (!flag)
                {
                    foreach (var mallID in user.MallIDList)
                    {
                        foreach (var mallID1 in currentUser.MallIDList)
                        {
                            if (mallID == mallID1)
                            {
                                flag = true;
                                break;
                            }
                        }
                    }
                }
            }

            return flag;
        }

        /// <summary>
        /// 挂起一会儿(100ms为单位)
        /// </summary>
        public void HangMoment(int num = 5)
        {
            int msUnit = 100;
            DateTime startTime = DateTime.Now;

            while ((DateTime.Now - startTime).TotalMilliseconds < msUnit * num)
            {
                //To do nothing ,just hang there...
            }
        }

        protected override void OnException(ExceptionContext filterContext)
        {
            if (filterContext.Exception is System.Web.HttpRequestValidationException)
            {
                filterContext.Result = Json(new { success = false, err = "操作失败，不允许输入脚本！" });
                filterContext.ExceptionHandled = true;
            }
            else
            {
                if (WebConfig.EnvironmentType == "2")
                {
                    CommomBLL.Goto500Error();
                }
            }
            base.OnException(filterContext);
        }
    }
}