using Mc.MPAuth.Open.ContractModel;
using System;
using System.Linq;
using System.Web.Mvc;

namespace Mc.MPAuth.Open.Client.FW.Auth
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
        /// <param name="gids">集团ID</param>
        /// <param name="subgids">子集团ID</param>
        /// <param name="mids">商场ID</param>
        /// <param name="sids">商户ID</param>
        /// <param name="filterContext">请求上下文</param>
        /// <param name="loginRedirectAction">登录跳转</param>
        /// <param name="noPermissionRedirectAction">无权限跳转</param>
        public static void Init(IAuthorize authorze, string gids, string subgids, string mids,string sids, ActionExecutingContext filterContext,
            Action<ActionExecutingContext> loginRedirectAction,
            Action<ActionExecutingContext> noPermissionRedirectAction)
        {
            var identity = authorze.Identity = new IdentityContext();
            var cmsUser = authorze.Identity.CMSUser = WebSiteAuth.GetLoginUser();

            if (authorze.Identity.CMSUser == null)
            {
                loginRedirectAction(filterContext);
                return;
            }

            #region 获取登录平台信息
            long gid = 0;
            long mid = 0;
            long sid = 0;
            #region 取Request参数
            if (long.TryParse(gids, out gid))
            {
                if (gid > 0)
                {
                    identity.IsGroupPlatform = true;
                    identity.GroupID = gid;
                }
            }
            if (long.TryParse(mids, out mid))
            {
                if (mid > 0)
                {
                    identity.IsMallPlatform = true;
                    identity.MallID = mid;
                }
            }
            if (long.TryParse(sids, out sid))
            {
                if (sid > 0)
                {
                    identity.IsShopPlatform = true;
                    identity.ShopID = sid;
                }
            }
            #endregion
            // 如果是子集团层 把他当成集团层
            if (!string.IsNullOrWhiteSpace(subgids))
            {
                if (cmsUser.IdentityType == CMSUserType.MallGroupUser && cmsUser.GroupIDList != null && cmsUser.GroupIDList.Count > 0)
                {
                    gid = identity.GroupID = cmsUser.GroupIDList.First();
                    identity.IsGroupPlatform = true;
                }
            }
            #region 没有Request参数就取用户参数
            if (!identity.IsMallPlatform && !identity.IsGroupPlatform)
            {
                if (cmsUser.IdentityType == CMSUserType.MallGroupUser && cmsUser.GroupIDList != null && cmsUser.GroupIDList.Count > 0)
                {
                    gid = identity.GroupID = cmsUser.GroupIDList.First();
                    identity.IsGroupPlatform = true;
                }
                if ((cmsUser.IdentityType == CMSUserType.MallUser || cmsUser.IdentityType == CMSUserType.GroupMallUser) && cmsUser.MallIDList != null && cmsUser.MallIDList.Count > 0)
                {
                    mid = identity.MallID = cmsUser.MallIDList.First();
                    identity.IsMallPlatform = true;
                }
                if ((cmsUser.IdentityType == CMSUserType.ShopUser || cmsUser.IdentityType == CMSUserType.GroupShopUser) && cmsUser.ShopIDList != null && cmsUser.ShopIDList.Count > 0)
                {
                    mid = identity.ShopID = cmsUser.ShopIDList.First();
                    identity.IsShopPlatform = true;
                }
            }
            #endregion

            #endregion
            //校验集团平台权限
            if (identity.IsGroupPlatform)
            {
                if (!CheckGroupPermission(cmsUser, mid))
                {
                    if (noPermissionRedirectAction != null)
                    {
                        noPermissionRedirectAction(filterContext);
                    }
                    else
                    {
                        loginRedirectAction(filterContext);
                    }
                    return;
                }
            }
            //校验商场平台权限
            if (identity.IsMallPlatform)
            {
                if (!CheckMallPermission(cmsUser, mid))
                {
                    if (noPermissionRedirectAction != null)
                    {
                        noPermissionRedirectAction(filterContext);
                    }
                    else
                    {
                        loginRedirectAction(filterContext);
                    }
                    return;
                }
            }

            // 名称赋值
            var mallgroup = cmsUser.UserMallGroupList.Where(x => x.GroupID == gid).FirstOrDefault();
            if (mallgroup != null)
            {
                identity.GroupName = mallgroup.Name;
            }
            var mall = cmsUser.UserMallList.Where(x => x.MallID == mid).FirstOrDefault();
            if (mall != null)
            {
                identity.MallName = mall.Name;
            }
            //私有化CRMID赋值
        }
        /// <summary>
        /// 判断当前用户是否有权限操作相应集团
        /// </summary>
        /// <param name="cmsUser"></param>
        /// <param name="gid"></param>
        /// <returns></returns>
        public static bool CheckGroupPermission(CMSUserSModel cmsUser, long gid)
        {
            return cmsUser.IdentityType == CMSUserType.InnerUser
                || (cmsUser.GroupIDList != null && cmsUser.GroupIDList.Contains(gid));
        }
        /// <summary>
        /// 判断当前用户是否有权限操作相应商场
        /// </summary>
        /// <param name="cmsUser"></param>
        /// <param name="mid"></param>
        /// <returns></returns>
        public static bool CheckMallPermission(CMSUserSModel cmsUser, long mid)
        {
            return cmsUser.IdentityType == CMSUserType.InnerUser
                || (cmsUser.MallIDList != null && cmsUser.MallIDList.Contains(mid));
        }
    }
}
