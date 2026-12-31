using Mallcoo.PMS.Client;
using Mc.Mall.Enum;
using Mc.Mall.MP.Business.Export;
using Mc.Mall.MP.Repository;
using Mc.Mall.MP.WebSite.Filters;
using Mc.Mall.MP.WebSite.Util;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Mc.Mall.MP.WebSite.Controllers
{
    public class ExportController : BaseController
    {
        private ExportExcelRepo exportExcelRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ExportExcelRepo>();
            }
        }

        private ExportBusiness exportBusiness = new ExportBusiness();

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.ExportExcelList)]
        public async Task<ActionResult> ExportExcelList(long? mallID)
        {
            ViewBag.ExportExcelTypeDict = await exportBusiness.GetExportExcelTypeDict();
            if (mallID.HasValue)
            {
                ViewBag.mallID = mallID.Value;
            }
            return View();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="shopId"></param>
        /// <param name="jsFunc"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.ExportExcelList)]
        public async Task<ActionResult> ExportExcelListView(long? mallid, int? exportexceltype, DateTime? exportintimestart, DateTime? exportintimeend, ExportExcelStatus? exportexcelstatus, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            ViewBag.ExportExcelTypeDict = await exportBusiness.GetExportExcelTypeDict();
            if (!mallid.HasValue)
            {
                mallid = Identity.MallID;
            }
            var list = await exportExcelRepo.GetList(Identity.CMSUser.ID, mallid, exportexceltype, exportintimestart, exportintimeend, exportexcelstatus, null, pageIndex, pageSize);
            var count = await exportExcelRepo.GetCount(Identity.CMSUser.ID, mallid, exportexceltype, exportintimestart, exportintimeend, exportexcelstatus, null);

            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");

            ViewBag.list = list;
            ViewBag.pager = pager;
            return View();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.ExportExcelGroupList)]
        public async Task<ActionResult> ExportExcelGroup(long? mgroupID)
        {
            ViewBag.ExportExcelTypeDict = await exportBusiness.GetExportExcelTypeDict();
            if (mgroupID.HasValue)
            {
                ViewBag.mgroupID = mgroupID.Value;
            }
            return View();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="shopId"></param>
        /// <param name="jsFunc"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.ExportExcelGroupList)]
        public async Task<ActionResult> ExportExcelGroupListView(long? mgroupID, int? exportexceltype, DateTime? exportintimestart, DateTime? exportintimeend, ExportExcelStatus? exportexcelstatus, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            if (!mgroupID.HasValue)
            {
                mgroupID = Identity.GroupID;
            }
            var list = await exportExcelRepo.GetList(Identity.CMSUser.ID, null, exportexceltype, exportintimestart, exportintimeend, exportexcelstatus, mgroupID, pageIndex, pageSize);
            var count = await exportExcelRepo.GetCount(Identity.CMSUser.ID, null, exportexceltype, exportintimestart, exportintimeend, exportexcelstatus, mgroupID);

            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");

            ViewBag.list = list;
            ViewBag.pager = pager;
            return View();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="downloadUrl">下载地址</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.ExportExcelList)]
        public async Task DownLoadFile(long id)
        {
            var export = await exportExcelRepo.Get(id);

            if (export == null)
            {
                return;
            }
            //限制用户下载权限
            if (Identity.CMSUser.ID != export.UID)
            {
                return;
            }
            if (!string.IsNullOrEmpty(export.DownloadUrl))
            {
                exportBusiness.GetFileContent(Response, export.DownloadUrl.Replace("http:", ""));
            }
        }

    }
}