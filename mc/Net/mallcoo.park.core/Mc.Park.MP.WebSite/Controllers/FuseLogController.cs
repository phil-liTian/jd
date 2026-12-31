using Mc.Park.BaseRepository;
using Mc.Park.Entity;
using Mc.Park.Enum;
using Mc.Park.MP.WebSite.Filter;
using Mc.Park.MP.WebSite.Filters;
using Mc.Park.MP.WebSite.Util;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;
using System.Data;
using System.Web;

namespace Mc.Park.MP.WebSite.Controllers
{
    public class FuseLogController : BaseController
    {
        private static InterfaceConfigRepo configRepo = RepositoryContainer.Resolve<InterfaceConfigRepo>();
        private static InterfaceFuseLogRepo interfaceFuseLogRepo = RepositoryContainer.Resolve<InterfaceFuseLogRepo>();
        private static InterfaceRecoverLogRepo interfaceRecoverLogRepo = RepositoryContainer.Resolve<InterfaceRecoverLogRepo>();
        private static ParkExternCallRepo parkExternCallRepo = RepositoryContainer.Resolve<ParkExternCallRepo>();
        private string connStringHidden = DBConfig.ParkBackup.ConnString;
        private static OrderExportTaskRepo orderExportTaskRepo = RepositoryContainer.Resolve<OrderExportTaskRepo>();

        [CheckPermission(ParkPermission.FuseOper)]
        public ActionResult List()
        {
            return View();
        }

        /// <summary>
        ///  停车场外部调用日志列表
        /// </summary>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="jsFunc"></param>
        /// <param name="keyword"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(ParkPermission.FuseOper)]
        public async Task<ActionResult> ListView(DateTime? startTime, DateTime? endTime, string jsFunc, string method = "", string keyword = "", int pageIndex = 1, int pageSize = 10)
        {
            var fuseLogList = await interfaceFuseLogRepo.GetList(Identity.MallID, startTime: startTime, endTime: endTime, method: method, keyword: keyword, pageIndex: pageIndex, pageSize: pageSize);
            var count = await interfaceFuseLogRepo.GetCount(Identity.MallID, startTime: startTime, endTime: endTime, method: method, keyword: keyword);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");

            ViewBag.FuseLogList = fuseLogList;
            ViewBag.pager = pager;

            return View();
        }

        /// <summary>
        /// 恢复
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(ParkPermission.FuseOper)]
        [MallPermission]
        public async Task<JsonResult> Recovery(long mallID, string id)
        {
            bool flag = false;
            string msg = "恢复成功";

            var fuseLog = await interfaceFuseLogRepo.GetAsync(x => x.ID == id);
            if (fuseLog == null)
            {
                msg = "未找到熔断日志";
                return Json(new { success = flag, msg = msg });
            }

            if (fuseLog.MallID != mallID)
            {
                return Json(new
                {
                    success = false,
                    err = CommonBLL.GetErrorMallIDRoleText()
                });
            }
            //await configRepo.UpdateOneAsync(x => x.ID == fuseLog.InterfaceID, x => x.Set(m => m.MethodConfigs[fuseLog.MethodIndex].Status, Status.Normal), writeConcern: MongoDB.Driver.WriteConcern.Acknowledged);
            //await interfaceFuseLogRepo.UpdateOneAsync(x => x.ID == fuseLog.ID, x => x.Set(f => f.IsRecovery, true).Set(f => f.RecoverState, 2), writeConcern: MongoDB.Driver.WriteConcern.Acknowledged);
            //await interfaceRecoverLogRepo.UpdateOneAsync(x => x.InterfaceFuseLogID == fuseLog.ID, x => x.Set(f => f.IsRecovery, true).Set(f => f.Remark, "手动恢复").Set(f => f.UpdateTime, DateTime.Now).Set(f => f.Updator, Identity.CMSUser.Name), writeConcern: MongoDB.Driver.WriteConcern.Acknowledged);
            await configRepo.UpdateStatusAsync(fuseLog.InterfaceID, fuseLog.MethodIndex, Identity.CMSUser.Name + "手动恢复");
            await interfaceFuseLogRepo.RecoveryAsync(fuseLog.ID, Identity.CMSUser.Name + "手动恢复");
            var interfaceRecoverLog = await interfaceRecoverLogRepo.GetAsync(x => x.InterfaceFuseLogID == fuseLog.ID);
            if (interfaceRecoverLog != null)
                await interfaceRecoverLogRepo.RecoveryAsync(interfaceRecoverLog.ID, Identity.CMSUser.Name + "手动恢复");
            flag = true;
            return Json(new { success = flag, msg = msg });
        }

        public const string ExportFail = "ExportFail";

        [CheckPermission(ParkPermission.FuseOper)]
        public async Task DownloadActionExport(string id)
        {
            var fuseLog = await interfaceFuseLogRepo.GetAsync(id);
            if (fuseLog == null)
            {
                await Response.WriteAsync("<script>alert('has no log!');history.go(-1);</script>");
                return;
            }

            var listExporting = await orderExportTaskRepo.GetExportList(fuseLog.MallID, ExportStatus.Exporting, DateTime.Now.AddMinutes(-3));
            if (listExporting != null && listExporting.Count > 0)
            {
                //存在正在导出列表
                HttpContext.Response.Cookies.Append(ExportFail, HttpUtility.UrlEncode("正在导出，请等待"), new CookieOptions { Expires = DateTime.Now.AddYears(3) });
                Response.Redirect("/OrderExport/ExportTaskList?mallID=" + fuseLog.MallID + "&GroupID=6");
            }
            else
            {
               
                string taskId = await parkExternCallRepo.Export_Extend(mallID: fuseLog.MallID, startTime: fuseLog.StartTime.AddMinutes(-5), endTime: fuseLog.CreateTime, method: fuseLog.MethodName, Identity.CMSUser.ID, Identity.CMSUser.Name, connStringHidden);
                try
                {
                    Response.Redirect("/OrderExport/ExportTaskList?mallID=" + fuseLog.MallID + "&id=" + taskId + "&GroupID=6");
                }
                catch (Exception ex)
                {

                }
            }

        }


        /// <summary>
        /// 下载
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [CheckPermission(ParkPermission.FuseOper)]
        public async Task DownloadAction(string id)
        {
            var fuseLog = await interfaceFuseLogRepo.GetAsync(id);
            if (fuseLog == null)
            {
                await Response.WriteAsync("<script>alert('未找到熔断日志');history.go(-1);</script>");
                return;
            }

            var list = await parkExternCallRepo.GetList(mallID: fuseLog.MallID, startTime: fuseLog.StartTime.AddMinutes(-5), endTime: fuseLog.CreateTime, method: fuseLog.MethodName, keyword: "", pageIndex: 0, pageSize: 0);
            if (list != null && list.Count() > 0)
            {
                var title = "停车场触发熔断日志";

                //导出Excel文件
                string fileName = string.Format("{0}({1})", title, DateTime.Now.ToString("yyyyMMddHHmmss"));
                DataTable dt = GetDataTable(list);
                ExcelUtil.ExportDownload(dt, fileName);
            }
            else
            {
                await Response.WriteAsync("<script>alert('没有可以导出的数据');history.go(-1);</script>");
                return;
            }
        }

        private DataTable GetDataTable(List<ParkExternCall> list)
        {
            var table = new DataTable();
            table.Columns.Add("方法名称", typeof(string));
            table.Columns.Add("方法描述", typeof(string));
            table.Columns.Add("请求链接", typeof(string));
            table.Columns.Add("请求方式", typeof(string));
            table.Columns.Add("请求头部", typeof(string));
            table.Columns.Add("请求数据", typeof(string));
            table.Columns.Add("返回数据", typeof(string));
            table.Columns.Add("请求时间", typeof(string));
            table.Columns.Add("请求耗时（毫秒）", typeof(string));

            foreach (var model in list.Where(x => x.Mills > 0))
            {
                DataRow row = table.NewRow();
                row["方法名称"] = model.Method;
                row["方法描述"] = model.Memo == null ? "" : model.Memo;
                row["请求链接"] = model.Url == null ? "" : model.Url;
                row["请求方式"] = model.RequestType == null ? "" : model.RequestType;
                row["请求头部"] = model.Header == null ? "" : model.Header;
                row["请求数据"] = model.Request == null ? "" : model.Request;
                row["返回数据"] = model.Response == null ? "" : model.Response;
                row["请求时间"] = model.StartTime == null ? "" : model.StartTime;
                row["请求耗时（毫秒）"] = model.Mills;
                table.Rows.Add(row);
            }

            return table;
        }
    }
}