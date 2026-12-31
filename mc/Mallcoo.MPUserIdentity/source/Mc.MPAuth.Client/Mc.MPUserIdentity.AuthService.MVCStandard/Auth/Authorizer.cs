using Mc.MPUserIdentity.ContractModel;
using Mc.MPUserIdentity.Enum;
using System;
using System.Linq;

namespace Mc.MPUserIdentity.AuthService.Client.Auth
{
    /// <summary>
    /// 
    /// </summary>
    public static class Authorizer
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="authorze"></param>
        /// <param name="mgroupIDQs"></param>
        /// <param name="mallIDQs"></param>
        /// <param name="shopIDQs"></param>
        /// <param name="loginRedirectAct"></param>
        /// <param name="status"></param>
        /// <param name="redirectMallErrAct">商场错误页面</param>
        /// <param name="redirectShopErrAct">商家错误页面</param>
        /// <param name="maintenanceTipsAct">维保信息</param>
        /// <param name="isJudge">是否判断维保信息</param>
        /// <param name="isJudgeMall">是否判商场信息</param>
        /// <param name="loginInRedirectAct">登录页面强制修改密码使用</param>
        public static void Init(IAuthorize authorze, string mgroupIDQs, string mallIDQs, string shopIDQs, Action<object> loginRedirectAct, object status,
            Action<object> redirectMallErrAct, Action<object> redirectShopErrAct, Action<object> maintenanceTipsAct, bool isJudge = false, bool isJudgeMall = true, Action<object> loginInRedirectAct = null)
        {
            var identity = authorze.Identity = new IdentityContext();
            var cmsUser = authorze.Identity.CMSUser = WebSiteAuth.GetLoginUser();

            if (authorze.Identity.CMSUser == null)
            {
                loginRedirectAct(status);
                return;
            }

            #region  单商家、单商场、集团商场用户 判断用户是否通过强制修改密码判断
            if (cmsUser.IdentityType == CMSUserType.ShopUser
                || cmsUser.IdentityType == CMSUserType.MallUser
                || cmsUser.IdentityType == CMSUserType.MallGroupUser
             )
            {
                //这时能取到用户时间直接传给接口判断
                int days = -100; //
                #region 拼接查询判断参数
                if (cmsUser.ModifyPasswordTime.HasValue)
                    days = (DateTime.Now - cmsUser.ModifyPasswordTime.Value).Days;
                var authConfigModel = new GetAuthConfigModel();
                authConfigModel.UpdateDays = days;
                switch (cmsUser.IdentityType)
                {
                    case CMSUserType.ShopUser:
                        authConfigModel.AuthOrgType = AuthOrgType.Shop;
                        authConfigModel.MallID = cmsUser.MallIDList.FirstOrDefault();
                        break;
                    case CMSUserType.MallUser:
                        authConfigModel.AuthOrgType = AuthOrgType.Mall;
                        authConfigModel.MallID = cmsUser.MallIDList.FirstOrDefault();
                        break;
                    default://集团商场
                        authConfigModel.AuthOrgType = AuthOrgType.Group;
                        authConfigModel.GroupID = cmsUser.GroupIDList.FirstOrDefault();
                        break;
                }
                #endregion

                //调用客户端 判断验证是否通过 
                try
                {
                    var passwordValidIsPass = AuthAPIClient.GetInstance.IsPasswordEffect(authConfigModel);
                    if (!passwordValidIsPass)
                    {
                        loginInRedirectAct(status);
                        return;
                    }
                }
                catch
                {
                    //防止接口发布慢，找不到
                }
            }

            #endregion

            #region 获取登录平台信息

            long mgroupID = 0;
            long mallID = 0;
            long shopID = 0;

            #region 取Request参数
            if (!string.IsNullOrWhiteSpace(mgroupIDQs))
            {
                mgroupID = Convert.ToInt64(mgroupIDQs);
                if (mgroupID > 0)
                {
                    identity.IsGroupPlatform = true;
                    identity.GroupID = mgroupID;
                }
            }
            if (!string.IsNullOrWhiteSpace(mallIDQs))
            {
                mallID = Convert.ToInt64(mallIDQs);
                if (mallID > 0)
                {
                    identity.IsMallPlatform = true;
                    identity.MallID = mallID;
                }
            }
            if (!string.IsNullOrWhiteSpace(shopIDQs))
            {
                shopID = Convert.ToInt64(shopIDQs);
                if (shopID > 0)
                {
                    identity.IsShopPlatform = true;
                    identity.ShopID = shopID;
                }
            }
            #endregion

            #region 没有Request参数就取用户参数
            if (!identity.IsMallPlatform && !identity.IsShopPlatform && !identity.IsGroupPlatform)
            {
                if (cmsUser.IdentityType == CMSUserType.MallGroupUser)
                {
                    mgroupID = cmsUser.GroupIDList.First();
                    identity.GroupID = mgroupID;
                    identity.IsGroupPlatform = true;
                    //identity.IsMallPlatform = false;
                    //identity.IsShopPlatform = false;
                }
                else if (cmsUser.IdentityType == CMSUserType.MallUser)
                {
                    mallID = cmsUser.MallIDList.First();
                    identity.IsMallPlatform = true;
                    identity.MallID = mallID;

                    //identity.IsShopPlatform = false;
                }
                else if (cmsUser.IdentityType == CMSUserType.ShopUser)
                {
                    mallID = cmsUser.MallIDList.First();
                    identity.MallID = mallID;
                    //identity.IsMallPlatform = false;

                    shopID = cmsUser.ShopIDList.First();
                    identity.IsShopPlatform = true;
                    identity.ShopID = shopID;
                }

            }
            #endregion

            #region 获取平台信息

            #endregion
            PlatformModel platform = null;
            if (shopID > 0 || mallID > 0 || mgroupID > 0)
            {
                platform = AuthAPIClient.GetInstance.GetPlatformInfo(shopID, mallID, mgroupID);
                if (platform == null)
                {
                    throw new Exception("获取platform信息失败");
                }
                identity.MallName = platform.MallName;
                identity.ShopName = platform.ShopName;
                identity.GroupName = platform.GroupName;
                if (isJudgeMall)
                {
                    if (!platform.IsMallEffective)
                    {
                        if (redirectMallErrAct == null)
                        {
                            loginRedirectAct(status);
                        }
                        else
                        {
                            redirectMallErrAct(status);
                        }
                        return;
                    }
                    if (!platform.IsShopEffective)
                    {
                        if (redirectShopErrAct == null)
                        {
                            loginRedirectAct(status);
                        }
                        else
                        {
                            redirectShopErrAct(status);
                        }
                        return;
                    }
                }
            }

            #endregion

            if (identity.IsMallPlatform)
            {
                if (!CheckMallPermission(cmsUser, mallID))
                {
                    loginRedirectAct(status);
                    return;
                }
            }

            if (identity.IsShopPlatform)
            {
                if (!CheckShopPermission(cmsUser, shopID, platform))
                {
                    loginRedirectAct(status);
                    return;
                }
            }
            if (identity.GroupID > 0)
            {
                if (!CheckMallGroupPermission(cmsUser, mgroupID))
                {
                    loginRedirectAct(status);
                    return;
                }
            }

            #region 维保信息判断
            //if (mallID > 0 && isJudge)
            //{
            //    var maintenanceResult = AuthAPIClient.GetInstance.GetMaintenanceByMallID(mallId: mallID);
            //    if (maintenanceResult.Code == Code.CodeEnum.Success && maintenanceResult.Data == false)
            //    {
            //        maintenanceTipsAct(status);
            //        return;
            //    }
            //}
            #endregion 
        }

        /// <summary>
        /// 对之前的兼容
        /// </summary>
        /// <param name="authorze"></param>
        /// <param name="mallIDQs"></param>
        /// <param name="shopIDQs"></param>
        /// <param name="loginRedirectAct"></param>
        /// <param name="status"></param>
        public static void Init(IAuthorize authorze, string mallIDQs, string shopIDQs, Action<object> loginRedirectAct, object status)
        {
            var identity = authorze.Identity = new IdentityContext();
            var cmsUser = authorze.Identity.CMSUser = WebSiteAuth.GetLoginUser();

            if (authorze.Identity.CMSUser == null)
            {
                loginRedirectAct(status);
                return;
            }

            long mallID = 0;
            long shopID = 0;

            //url 上有shopId或mallId
            if (!string.IsNullOrWhiteSpace(mallIDQs))
            {
                mallID = Convert.ToInt64(mallIDQs);
                if (mallID > 0)
                {
                    identity.IsMallPlatform = true;
                    identity.MallID = mallID;
                }
            }

            if (!string.IsNullOrWhiteSpace(shopIDQs))
            {
                shopID = Convert.ToInt64(shopIDQs);
                if (shopID > 0)
                {
                    identity.IsShopPlatform = true;
                    identity.ShopID = shopID;
                }
            }

            //默认从账号类型中判断
            if (!identity.IsMallPlatform && !identity.IsShopPlatform)
            {
                if (cmsUser.IdentityType == CMSUserType.MallUser)
                {
                    mallID = cmsUser.MallIDList.First();
                    identity.IsMallPlatform = true;
                    identity.MallID = mallID;

                    identity.IsShopPlatform = false;
                }
                else if (cmsUser.IdentityType == CMSUserType.ShopUser)
                {
                    mallID = cmsUser.MallIDList.First();
                    identity.MallID = mallID;
                    identity.IsMallPlatform = false;

                    shopID = cmsUser.ShopIDList.First();
                    identity.IsShopPlatform = true;
                    identity.ShopID = shopID;
                }
            }

            PlatformModel platform = null;
            if (shopID > 0 || mallID > 0)
            {
                platform = AuthAPIClient.GetInstance.GetPlatformInfo(shopID, mallID, 0);
                if (platform == null)
                {
                    throw new Exception("获取platform信息失败");
                }
                identity.MallName = platform.MallName;
                identity.ShopName = platform.ShopName;

                if (!platform.IsMallEffective || !platform.IsShopEffective)
                {
                    loginRedirectAct(status);
                    return;
                }
            }

            if (identity.IsMallPlatform)
            {
                if (!CheckMallPermission(cmsUser, mallID))
                {
                    loginRedirectAct(status);
                    return;
                }
            }

            if (identity.IsShopPlatform)
            {
                if (!CheckShopPermission(cmsUser, shopID, platform))
                {
                    loginRedirectAct(status);
                    return;
                }
            }
        }
        /// <summary>
        /// 判断当前用户是否有权限操作相应集团
        /// </summary>
        /// <param name="cmsUser"></param>
        /// <param name="mallGroupId"></param>
        /// <returns></returns>
        public static bool CheckMallGroupPermission(CMSUserSModel cmsUser, long mallGroupId)
        {
            var flag = false;

            flag = cmsUser.IdentityType == CMSUserType.InnerUser
                || (cmsUser.GroupIDList != null && cmsUser.GroupIDList.Contains(mallGroupId));

            return flag;
        }
        /// <summary>
        /// 判断当前用户是否有权限操作相应商场
        /// </summary>
        /// <param name="cmsUser"></param>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public static bool CheckMallPermission(CMSUserSModel cmsUser, long mallId)
        {
            var flag = false;

            flag = cmsUser.IdentityType == CMSUserType.InnerUser
                || (cmsUser.MallIDList != null && cmsUser.MallIDList.Contains(mallId));

            return flag;
        }

        /// <summary>
        /// 判断当前用户是否有权限操作相应商家
        /// </summary>
        /// <param name="cmsUser"></param>
        /// <param name="shopId">商户id</param>
        /// <param name="platform"></param>
        /// <returns></returns>
        public static bool CheckShopPermission(CMSUserSModel cmsUser, long shopId, PlatformModel platform)
        {
            var flag = true;
            if (platform == null)
                platform = new PlatformModel();
            flag = cmsUser.IdentityType == CMSUserType.InnerUser
                            || (cmsUser.ShopIDList != null && cmsUser.ShopIDList.Contains(shopId))
                            || (
                                    (cmsUser.IdentityType == CMSUserType.MallUser ||
                                    cmsUser.IdentityType == CMSUserType.GroupMallUser ||
                                    cmsUser.IdentityType == CMSUserType.MallGroupUser ||
                                    cmsUser.IdentityType == CMSUserType.OperatingUser) &&
                                    cmsUser.MallIDList != null &&
                                    cmsUser.MallIDList.Contains(platform.MallID)
                               );

            return flag;
        }
    }
}
