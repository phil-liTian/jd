using System.Web;
using Mc.CardVoucher.Entity;
using Mc.CardVoucher.MP.Service;
using Mc.CardVoucher.MP.WebSite.Core;
using Microsoft.AspNetCore.Mvc;

namespace Mc.CardVoucher.MP.WebSite.Controllers
{
    public class ExportController : BaseController
    {
        private static UserExportTaskService uetSer = new UserExportTaskService();

        /// <summary>
        /// 
        /// </summary>
        private static GeneratePDFService gpSer = new GeneratePDFService();

        #region 下载列表

        /// <summary>
        /// 下载列表
        /// </summary>
        /// <returns></returns>
        public ActionResult List()
        {
            ViewBag.Title = "券导出列表下载";
            return View();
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
        public async Task<ActionResult> ListView(UserExportTask uet, DateTime? createTimeBegin, DateTime? createTimeEnd, int pageIndex, int pageSize)
        {
            uet.MallID = MallID;
            uet.UID = currentUser.ID;
            var resultData = await uetSer.GetExportList(uet, createTimeBegin, createTimeEnd, pageIndex: pageIndex, pageSize: pageSize);
            if (resultData.Code == Enum.Code.Success)
            {
                var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, resultData.Count, "CardVoucherExport.getList({0})");
                ViewBag.List = resultData.Data;
                ViewBag.pager = pager;
            }
            ViewBag.CurrentUserName = currentUser.Name;
            return View();
        }

        /// <summary>
        /// 下载文件
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task DownloadFile(long id)
        {
            UserExportTask uet = await uetSer.GetByID(id, currentUser.ID);

            string sessiong = Request.Cookies.TryGetValue("mp_session", out var sessionValue) ? sessionValue : string.Empty;

            await Mc.MultiMedia.OSS.Client.Core.PubUtil.DownLoad(uet.DownloadUrl, Mc.MultiMedia.OSS.Client.Core.Enum.AuthType.Secret);
        }
        #endregion

        #region PDF下载地址

        public ActionResult PDFList(long mallID)
        {
            ViewBag.Title = "PDF下载";
            ViewBag.MallID = mallID;
            return View();
        }

        /// <summary>
        /// 列表
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="jsFunc"></param>
        /// <param name="isSuccess"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<ActionResult> PDFListView(long mid, DateTime? startTime, DateTime? endTime, Enum.ExportTaskStatus status, string jsFunc, bool? isSuccess = null, int pageIndex = 1, int pageSize = 10)
        {
            int skip = (pageIndex - 1) * pageSize;
            var turpList = await gpSer.GetTupleList(mid: mid, uid: currentUser.ID, status: status, startTime: startTime, endTime: endTime, isSuccess: isSuccess, skip: skip, limit: pageSize);
            ViewBag.CurrentUserName = currentUser.Name;
            ViewBag.List = turpList.Item1;
            ViewBag.pager = new Pager().GetJumperForAjax(pageIndex, pageSize, turpList.Item2, jsFunc + "({0})");
            return View();
        }

        #endregion

    }
}