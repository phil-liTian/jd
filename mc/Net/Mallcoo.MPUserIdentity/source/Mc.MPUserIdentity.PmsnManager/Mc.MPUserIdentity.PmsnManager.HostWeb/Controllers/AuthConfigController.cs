using Mc.MPUserIdentity.Business;
using Mc.MPUserIdentity.Entity;
using Mc.MPUserIdentity.Enum;
using Mc.MPUserIdentity.PmsnManager.HostWeb.Core;
using Mc.MPUserIdentity.PmsnManager.HostWeb.Filters;
using Mc.MPUserIdentity.PmsnManager.HostWeb.Util;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Mc.MPUserIdentity.PmsnManager.HostWeb.Controllers
{
    public class AuthConfigController : BaseController
    {
        private AuthConfigBiz _biz = new AuthConfigBiz();
        private SPMallBiz _mallBiz = new SPMallBiz();

        [CheckPermission(PermissionList.AuthConfigList)]
        public ActionResult List()
        {
            return View();
        }
        [CheckPermission(PermissionList.AuthConfigList)]
        public ActionResult ListView(int? orgType, long? orgID, string orgName, bool? isAutoLogOut, bool? isAuth, int? authType, int pageIndex = 1, int pageSize = 10, string jsFunc = "")
        {
            #region 数据权限  
            //为null的不限制查询   为空集合的限制查询-代表无权限  有值集合查询对应的数据
            List<long> groupIdList = new List<long>();
            List<long> mallIdList = Identity.CMSUser.MallIDList;
            if (Identity.CMSUser.IdentityType == CMSUserType.InnerUser)
            {
                groupIdList = null;
                mallIdList = null;
            }
            if (Identity.CMSUser.IdentityType == CMSUserType.OperatingUser || Identity.CMSUser.IdentityType == CMSUserType.MallGroupUser)
            {
                groupIdList = Identity.CMSUser.GroupIDList;
            }
            #endregion

            var result = _biz.GetConfigList(orgType, orgID, orgName, isAutoLogOut, isAuth, authType, groupIdList, mallIdList, pageIndex, pageSize);
            ViewBag.List = result.Item2;
            ViewBag.pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)result.Item1, jsFunc + "({0})");
            return View();
        }

        [CheckPermission(PermissionList.AuthConfigEdit)]
        public ActionResult Edit(long id = 0)
        {
            ViewBag.MallList = _mallBiz.GetMallByCmsUser(Identity.CMSUser.MallIDList);
            ViewBag.GroupList = _mallBiz.GetGroupByCmsUser(Identity.CMSUser.GroupIDList);
            if (id > 0)
            {
                ViewBag.Model = _biz.GetConfigByID(id);
            }
            ViewBag.IdentityType = Identity.CMSUser.IdentityType;
            return View();
        }
        [CheckPermission(PermissionList.AuthConfigEdit)]
        public JsonResult PostEdit(AuthConfig config)
        {
            if (config == null)
            {
                return Json(new { code = 0, message = "参数为空" });
            }
            if (config.IsForceModifyPassword && config.ModifyValidDays < 1)
            {
                return Json(new { code = 0, message = "密码修改周期必须大于等于1天" });
            }
            #region 验重
            if (config.MallID > 0 || config.GroupID > 0)
            {
                var exist = _biz.GetByMallGroup(mallID: config.MallID, groupID: config.GroupID, authOrgType: config.AuthOrgType, excludeId: config.ID);
                if (exist != null)
                {
                    return Json(new { code = 0, message = "请勿重复创建配置" });
                }
            }

            #endregion

            var result = _biz.Save(config.ID, config, Identity.CMSUser.ID, Identity.CMSUser.Name);

            return Json(new { code = result.Item1, message = result.Item2 });
        }
        /// <summary>
        /// 查询当前用户是否需要开启闲置退出
        /// </summary>
        /// <returns></returns>
        public JsonResult GetUserAuthConfig()
        {
            try
            {
                var user = Identity.CMSUser;
                if (user != null)
                {
                    if (user.IdentityType == MPUserIdentity.Enum.CMSUserType.ShopUser && user.MallIDList != null && user.MallIDList.Count > 0)
                    {
                        var authConfig = _biz.GetByMallGroup(mallID: user.MallIDList.FirstOrDefault(), authOrgType: AuthOrgType.Shop);
                        if (authConfig != null && authConfig.IsAutoLogOut)
                        {
                            return Json(new { IsAutoLogOut = true, AutoLogOutMinute = authConfig.AutoLogOutMinute });
                        }
                    }
                    if (user.IdentityType == MPUserIdentity.Enum.CMSUserType.MallUser && user.MallIDList != null && user.MallIDList.Count > 0)
                    {
                        var authConfig = _biz.GetByMallGroup(mallID: user.MallIDList.FirstOrDefault(), authOrgType: AuthOrgType.Mall);
                        if (authConfig != null)
                        {
                            return Json(new { IsAutoLogOut = true, AutoLogOutMinute = authConfig.AutoLogOutMinute });
                        }
                    }
                    if (user.IdentityType == MPUserIdentity.Enum.CMSUserType.MallGroupUser && user.GroupIDList != null && user.GroupIDList.Count > 0)
                    {
                        var authConfig = _biz.GetByMallGroup(groupID: user.GroupIDList.FirstOrDefault(), authOrgType: AuthOrgType.Group);
                        if (authConfig != null)
                        {
                            return Json(new { IsAutoLogOut = true, AutoLogOutMinute = authConfig.AutoLogOutMinute });
                        }
                    }
                }

            }
            catch (Exception ex)
            {
            }
            return Json(new { });
        }

    }
}