using Mc.MPUserIdentity.Enum;
using Newtonsoft.Json;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.WebSite.Core;
using ShoppingMall.CMS.WebSite.Core.APIClient;
using ShoppingMall.CMS.WebSite.Filters;
using ShoppingMall.CMS.WebSite.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;
using Mc.MPUserIdentity.AuthService.Client.Auth;
using Mallcoo.PMS.Contract.Enums;

namespace ShoppingMall.CMS.WebSite.Controllers
{
    /// <summary>
    /// 
    /// </summary>
#if DEBUG
    [CheckLogin(isCrossDomain: true, order: -1)]
#else 
    [CheckLogin(order:-1)]
#endif
    [Basic(Order = 0)]
    public class BaseController : Controller, Mc.MPUserIdentity.AuthService.Client.Auth.IAuthorize
    {

        /// <summary>
        /// 销控项目代码
        /// </summary>
        protected const string ProdCode = "XTSCShoppingMall";

        /// <summary>
        /// 当前用户
        /// </summary>
        public IdentityContext Identity { get; set; }


        /// <summary>
        /// 序列化设置
        /// </summary>
        protected static readonly JsonSerializerSettings settings = new JsonSerializerSettings()
        {
            NullValueHandling = NullValueHandling.Ignore,
            MissingMemberHandling = MissingMemberHandling.Ignore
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
        /// 商家ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 商户名称
        /// </summary>
        public string ShopName { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        /// 是否商场用户
        /// </summary>
        public bool IsMallUser { get; set; }

        /// <summary>
        /// 是否商家用户
        /// </summary>
        public bool IsShopUser { get; set; }

        /// <summary>
        /// 是否公共商品库用户
        /// </summary>
        public bool IsPCLUser { get; set; }

        /// <summary>
        /// 用户信息
        /// </summary>
        public Mc.MPUserIdentity.ContractModel.CMSUserSModel CurrentCMSUser
        {
            get
            {
                return Identity.CMSUser;
            }
        }

        /// <summary>
        /// 异常页面
        /// </summary>
        /// <returns></returns>
        public ActionResult RedirectError()
        {
            return Redirect("/Home/IndexError");
        }

        /// <summary>
        /// 跳转到登录地址
        /// </summary>
        /// <returns></returns>
        public RedirectResult RedirectLogin()
        {
            var callbackUrl = WebConfig.LoginUrl + "?toUrl=" + HttpUtility.UrlEncode(WebConfig.SiteDomain + Request.RawUrl.Substring(1));
            return Redirect(callbackUrl);
        }

        /// <summary>
        /// 跳转到授权地址
        /// </summary>
        /// <returns></returns>
        public RedirectResult RedirectAccept()
        {
            var callbackUrl = WebConfig.AcceptUrl + "?callbackUrl=" + HttpUtility.UrlEncode(WebConfig.SiteDomain + Request.RawUrl.Substring(1));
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
                flag = CurrentCMSUser.IdentityType == CMSUserType.InnerUser
                    || CurrentCMSUser.MallIDList.Contains(mallID.Value);
            }
          
            return flag;
        }


        /// <summary>
        /// 判断当前用户是否有权限操作相应商家
        /// </summary>
        /// <param name="shopID">商户id</param>
        public bool CheckShopPermission(long? shopID)
        {
            var flag = true;

            if (shopID.HasValue)
            {
                flag = CurrentCMSUser.IdentityType == CMSUserType.InnerUser
                    || CurrentCMSUser.ShopIDList.Contains(shopID.Value)
                    || ((CurrentCMSUser.IdentityType == CMSUserType.MallUser || CurrentCMSUser.IdentityType == CMSUserType.OperatingUser || CurrentCMSUser.IdentityType == CMSUserType.GroupMallUser || CurrentCMSUser.IdentityType == CMSUserType.MallGroupUser) && CurrentCMSUser.MallIDList.Contains(MallShopClient.GetShopCompact(shopID.Value).MallID));
            }

            return flag;
        }

        /// <summary>
        /// 获取销控提醒文案
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="prodCode"></param>
        /// <returns></returns>
        public string GetMallMaint(long mallID, string prodCode)
        {
            var request = new Mallcoo.PMS.Contract.Request.GetMaintRequest();
            request.MallID = mallID;
            request.ProdCode = prodCode;
            string desc = "";
            var res = Mallcoo.PMS.Client.APIClient.GetInstance.GetMaintInfo(request);
            if (res.Code == Mallcoo.PMS.Code.CodeEnum.Success && res.Data != null && res.Data.Data != null)
            {
                int alertDays = res.Data.Data.AlertDays ?? 30;
                if (res.Data.Data.MaintStatus == MaintStatus.Normal || res.Data.Data.MaintStatus == MaintStatus.OnExpire)
                {
                    if (res.Data.Data.EndTime.Value.AddDays(-alertDays) <= DateTime.Now)
                    {
                        desc = $"您订购的电商系统将于{res.Data.Data.EndTime.ToString("yyyy年MM月dd日")}到期，逾期可能影响正常使用，请及时与平台管理员联系";
                    }
                }
                else if (res.Data.Data.EndTime.HasValue&& res.Data.Data.EndTime.Value<DateTime.Now)
                {
                    desc = $"您订购的电商系统已于{res.Data.Data.EndTime.ToString("yyyy年MM月dd日")}过期，如需续期请及时与平台管理员联系";
                }
            }
            return desc;
        }

    }
}