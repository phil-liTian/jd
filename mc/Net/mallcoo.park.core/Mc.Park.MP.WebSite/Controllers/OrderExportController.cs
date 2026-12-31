using Mc.MultiMedia.OSS.Client.Core;
using Mc.Park.BaseRepository;
using Mc.Park.Entity;
using Mc.Park.Enum;
using Mc.Park.MP.WebSite.Filter;
using Mc.Park.MP.WebSite.Filters;
using Mc.Park.MP.WebSite.Util;
using Microsoft.AspNetCore.Mvc;
using static ICSharpCode.SharpZipLib.Zip.ExtendedUnixData;

namespace Mc.Park.MP.WebSite.Controllers
{
    public class OrderExportController : BaseController
    {
        private static OrderExportTaskRepo orderExportTaskRepo = RepositoryContainer.Resolve<OrderExportTaskRepo>();

        public const string ExportFail = "ExportFail";

        private readonly IHttpContextAccessor httpContextAccessor;
        public OrderExportController(IHttpContextAccessor _httpContextAccessor)
        {
            this.httpContextAccessor = _httpContextAccessor;
        }

        /// <summary>
        /// 导出任务列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(ParkPermission.ParkFeeOrderManagerList)]
        public ActionResult ExportTaskList(string id=null)
        {
            ViewBag.Message = (HttpContext.Request.Cookies[ExportFail] == null ? "" : HttpContext.Request.Cookies[ExportFail]);
            Response.Cookies.Delete(ExportFail,new CookieOptions() { Expires= DateTime.Now.AddYears(-30) });
            ViewBag.id = id;
            return View();
        }

        /// <summary>
        /// 导出任务列表视图
        /// </summary>
        /// <returns></returns>
        [CheckPermission(ParkPermission.ParkFeeOrderManagerList)]
        [HttpPost]
        public async Task<ActionResult> ExportTaskListView(long? mallID,ExportStatus? exportStatus, string jsFunc, string id = null, string customName = "",string author="", int pageIndex = 1, int pageSize = 10)
        {
            var exportTaskList = await orderExportTaskRepo.GetList(mallID: Identity.MallID, exportStatus: exportStatus, customName: customName, author:Identity.CMSUser.Name, pageIndex: pageIndex, pageSize: pageSize);
            var count = await orderExportTaskRepo.GetCount(mallID: Identity.MallID, exportStatus: exportStatus, customName: customName, author: Identity.CMSUser.Name);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");
            ViewBag.exportTaskList = exportTaskList;
            ViewBag.pager = pager;
            ViewBag.id = id;

            return View();
        }

        /// <summary>
        /// 修改自定义名
        /// </summary>
        /// <param name="id"></param>
        /// <param name="name"></param>
        /// <returns></returns>
        [CheckPermission(ParkPermission.ParkFeeOrderManagerList)]
        [HttpPost]
        [MallPermission]
        public async Task<ActionResult> UpdateName(long mallID, string id, string name)
        {
            var flag = false;

            try
            {
                var orderExportTask = await orderExportTaskRepo.GetAsync(id);

                if (orderExportTask != null)
                {
                    if (orderExportTask.MallID != mallID)
                    {
                        return Json(new { success = flag, err = Util.CommonBLL.GetErrorMallIDRoleText() });
                    }

                    orderExportTask.CustomName = name;

                    await orderExportTaskRepo.UpdateOneAsync(x => x.ID == orderExportTask.ID, orderExportTask);
                    flag = true;
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }

            if (!flag)
            {
                return Json(new { success = flag, err = "名称修改失败,请检查数据" });
            }

            return Json(new { success = flag });
        }

        /// <summary>
        /// 下载
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [CheckPermission(ParkPermission.ParkFeeOrderManagerList)]
        [HttpPost]
        [MallPermission]
        public async Task<ActionResult>  DownloadAction(long mallID, string id)
        {
            var orderExportTask = await orderExportTaskRepo.GetAsync(id);
            if (orderExportTask != null)
            {
                if (orderExportTask.MallID != mallID)
                {
                    return Json(new { success = false, err = Util.CommonBLL.GetErrorMallIDRoleText() });
                }
                orderExportTask.DownLoadCount++;
                await orderExportTaskRepo.UpdateOneAsync(x => x.ID == orderExportTask.ID, orderExportTask);
            }
            return Json(new { success = true, url = orderExportTask.DownLoadUrl});
        }
        /// <summary>
        /// 下载
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [CheckPermission(ParkPermission.ParkFeeOrderManagerList)]
        [HttpGet]
        public async Task OssDownload(string url)
        {
            //注入httpContext
            Mc.MultiMedia.OSS.Client.Core.PubUtil.AddHttpContextAccessor(httpContextAccessor);
            await Mc.MultiMedia.OSS.Client.Core.PubUtil.DownLoad(url);
            //await PubUtil.DownLoad(url);
        }
        /// <summary>
        /// 重试
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [CheckPermission(ParkPermission.ParkFeeOrderManagerList)]
        [HttpPost]
        public ActionResult RetryAction(string id)
        {
            //todo 写入下载中心

            //var res = OrderExportService.Thrift.Rpc.OrderExportServiceProxy.Export(id);
            //if (res.Code != 0)
            //{
            //    return Json(new { success=false,err= res.Description });
            //}

            return Json(new { success = true, err = "" });
        }
    }
}