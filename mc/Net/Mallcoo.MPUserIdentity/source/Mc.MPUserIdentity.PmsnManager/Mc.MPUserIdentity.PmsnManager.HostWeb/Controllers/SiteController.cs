using Mc.MPUserIdentity.Business;
using Mc.MPUserIdentity.Entity;
using Mc.MPUserIdentity.Enum;
using Mc.MPUserIdentity.PmsnManager.HostWeb.Filters;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Mc.MPUserIdentity.PmsnManager.HostWeb.Controllers
{
    [TracingLog]
    public class SiteController : BaseController
    {
        /// <summary>
        /// 站点BIZ
        /// </summary>
        SiteBiz siteBiz = new SiteBiz();

        #region 列表 
        /// <summary>
        /// 站点列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.SiteList)]
        public ActionResult SiteList()
        {
            if (currentUser.IdentityType != CMSUserType.InnerUser)
            {
                return Redirect(string.Format("/Other/IndexError"));
            }
            return View();
        }

        /// <summary>
        /// 列表详细
        /// </summary>
        /// <param name="keyword"></param>
        /// <param name="status"></param>
        /// <param name="jsFunc"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.SiteList)]
        public ActionResult SiteListView(string keyword, Status? status, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            long count = 0;
            var list = siteBiz.GetSiteList(out count, keyword, status, true, pageIndex, pageSize);
            ViewBag.list = list;

            ViewBag.pager = new Util.Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");

            return View();
        }

        #endregion 


        /// <summary>
        /// 站点
        /// </summary>
        /// <param name="siteId">站点ID</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.SiteList)]
        public ActionResult SiteEdit(long? siteId)
        {
            if (currentUser.IdentityType != CMSUserType.InnerUser)
            {
                return Redirect(string.Format("/Other/IndexError"));
            }

            if (siteId.HasValue && siteId.Value > 0)
            {
                ViewBag.SiteModel = siteBiz.GetByID(siteId.Value);
            }
            return View();
        }

        /// <summary>
        /// 站点编辑
        /// </summary>
        /// <param name="siteformInfo">页面数据</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.SiteList)]
        public JsonResult PostSiteEdit(string siteformInfo)
        {
            bool isSuccess = false;
            Site siteModel = JsonConvert.DeserializeObject<Site>(siteformInfo, settings);
            //判断重复
            bool isExists = siteBiz.SiteDeclare(siteModel.ID, siteModel.Name);
            if (isExists == true)
            {
                return Json(new { success = isSuccess,mess="站点名称重复" });
            }
            else
            {
                if (siteModel.ID > 0)
                {
                    siteBiz.SiteModify(siteid: siteModel.ID, siteName: siteModel.Name, domainName: siteModel.DomainName, status: siteModel.Status, updator: currentUser.Name, updatorID: currentUser.ID);
                }
                else
                {
                    siteModel.CreatorID = currentUser.ID;
                    siteModel.Updator = currentUser.Name;
                    siteModel.UpdatorID = currentUser.ID;
                    siteBiz.SiteAdd(siteModel);
                }
                isSuccess = true;
                return Json(new { success = isSuccess });
            }
        }

	}
}