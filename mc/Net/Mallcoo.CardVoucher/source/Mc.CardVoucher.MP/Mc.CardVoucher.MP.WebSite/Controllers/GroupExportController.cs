using Mc.CardVoucher.Entity;
using Mc.CardVoucher.MP.Service;
using Mc.CardVoucher.MP.WebSite.Core;
using Mc.CardVoucher.MP.WebSite.Filters;
using Microsoft.AspNetCore.Mvc;

namespace Mc.CardVoucher.MP.WebSite.Controllers
{
    /// <summary>
    /// 集团层 - 下载列表 controller
    /// </summary>
    public class GroupExportController : BaseController
    {
        private static UserExportTaskService uetSer = new UserExportTaskService();
        
        /// <summary>
        /// 下载列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.cv_Group_ExportList)]
        public ActionResult List()
        {
            ViewBag.Title = "券导出列表下载";
            return View("~/Views/Export/List.cshtml");
        }

        /// <summary>
        /// 导出列表
        /// </summary>
        /// <param name="uet">导出</param>
        /// <param name="createTimeBegin"></param>
        /// <param name="createTimeEnd"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.cv_Group_ExportList)]
        public async Task<ActionResult> ListView(UserExportTask uet, DateTime? createTimeBegin, DateTime? createTimeEnd, int pageIndex, int pageSize)
        {
            uet.GroupID = MGroupID;
            uet.UID = currentUser.ID;
            var resultData = await uetSer.GetExportList(uet, createTimeBegin, createTimeEnd, pageIndex: pageIndex, pageSize: pageSize);
            if (resultData.Code == Enum.Code.Success)
            {
                var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, resultData.Count, "CardVoucherExport.getList({0})");
                ViewBag.List = resultData.Data;
                ViewBag.pager = pager;
            }
            ViewBag.CurrentUserName = currentUser.Name;
            return View("~/Views/Export/ListView.cshtml");
        }
    }
}