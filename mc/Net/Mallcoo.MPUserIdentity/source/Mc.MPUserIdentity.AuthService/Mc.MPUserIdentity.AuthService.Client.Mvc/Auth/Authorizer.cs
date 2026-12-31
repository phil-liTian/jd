using Mc.MPUserIdentity.AuthService.Client.Auth;
using Mc.MPUserIdentity.ContractModel;
using Mc.MPUserIdentity.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace Mc.MPUserIdentity.AuthService.Client.Mvc.Auth
{
    /// <summary>
    /// 
    /// </summary>
    public static class Authorizer
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="filterContext"></param>
        /// <param name="authorze"></param>
        /// <param name="LoginRedirectAct"></param>
        public static void Init(ActionExecutingContext filterContext, IAuthorize authorze, Func<ActionExecutingContext, RedirectResult> LoginRedirectAct)
        {
            var identity = authorze.Identity = new IdentityContext();
            var cmsUser = authorze.Identity.CMSUser = WebSiteAuth.GetLoginUser();

            if (authorze.Identity.CMSUser == null)
            {
                filterContext.Result = LoginRedirectAct(filterContext);
                return;
            }

            var request = filterContext.HttpContext.Request;
            //获取商场ID
            var mallIDQs = request["mallID"];
            //获取商家ID
            var shopIDQs = request["shopID"];
            long mallID = 0;
            long shopID = 0;

            //url 上有shopId或mallId
            if (!string.IsNullOrWhiteSpace(mallIDQs))
            {
                mallID = Convert.ToInt64(mallIDQs);
                identity.IsMallPlatform = true;
                identity.MallID = mallID;
            }

            if (!string.IsNullOrWhiteSpace(shopIDQs))
            {
                shopID = Convert.ToInt64(shopIDQs);
                identity.IsShopPlatform = true;
                identity.ShopID = shopID;
            }

            //默认从账号类型中判断
            if (!identity.IsMallPlatform && !identity.IsShopPlatform)
            {
                if (cmsUser.IdentityType == CMSUserType.MallUser)
                {
                    mallID = cmsUser.MallIDList.First();
                    identity.IsMallPlatform = true;
                    identity.MallID = mallID;
                }
                else if (cmsUser.IdentityType == CMSUserType.ShopUser)
                {
                    shopID = cmsUser.ShopIDList.First();
                    identity.IsShopPlatform = true;
                    identity.ShopID = shopID;
                }
            }

            PlatformModel platform = null;
            if (shopID > 0 && mallID > 0)
            {
                platform = AuthAPIClient.GetInstance.GetPlatformInfo(shopID, mallID);
                if (platform == null)
                {
                    throw new Exception("获取platform信息失败");
                }
                identity.MallName = platform.MallName;
                identity.ShopName = platform.ShopName;
            }

            if (identity.IsMallPlatform)
            {
                if (!CheckMallPermission(cmsUser, mallID))
                {
                    filterContext.Result = LoginRedirectAct(filterContext);
                    return;
                }
            }

            if (identity.IsShopPlatform)
            {
                if (!CheckShopPermission(cmsUser, shopID, platform))
                {
                    filterContext.Result = LoginRedirectAct(filterContext);
                    return;
                }
            }
        }

        /// <summary>
        /// 判断当前用户是否有权限操作相应商场
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public static bool CheckMallPermission(CMSUserSModel cmsUser, long mallId)
        {
            var flag = false;

            flag = cmsUser.IdentityType == CMSUserType.InnerUser
                || cmsUser.MallIDList.Contains(mallId);

            return flag;
        }

        /// <summary>
        /// 判断当前用户是否有权限操作相应商家
        /// </summary>
        /// <param name="shopId">商户id</param>
        public static bool CheckShopPermission(CMSUserSModel cmsUser, long shopId, PlatformModel platform)
        {
            var flag = true;
            if (platform == null)
                platform = new PlatformModel();
            flag = cmsUser.IdentityType == CMSUserType.InnerUser
                            || cmsUser.ShopIDList.Contains(shopId)
                            //|| ((currentUser.IdentityType == CMSUserType.MallUser || currentUser.IdentityType == CMSUserType.GroupMallUser) && currentUser.MallIDList.Contains(MallShopClient.GetShopCompact(shopID.Value).MallID));
                            || ((cmsUser.IdentityType == CMSUserType.MallUser || cmsUser.IdentityType == CMSUserType.GroupMallUser || cmsUser.IdentityType== CMSUserType.OperatingUser) && cmsUser.MallIDList.Contains(platform.MallID));

            return flag;
        }
    }
}
