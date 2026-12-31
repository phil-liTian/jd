using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using Microsoft.AspNetCore.Mvc;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Models;
using Mc.PayCenter.Enum;
using Mc.PayCenter.MP.Util;
using Mc.PayCenter.Service;
using Newtonsoft.Json;
using Mc.MPUserIdentity.Enum;

namespace Mc.PayCenter.MP.Controllers
{
    public class PosOrderController : BaseController
    {
        static readonly OfflineService Service = new OfflineService();
        /// <summary>
        /// 任务
        /// </summary>
        private static readonly ExportTaskService exportTaskSer = new ExportTaskService();
        public ActionResult OrderList()
        {
            ViewBag.MallId = MallID;
            return View();
        }

        public async Task<ActionResult> OrderListView(OfflineOrderSearchModel searchModel, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            //判断商场权限
            if (Identity.CMSUser.IdentityType != CMSUserType.InnerUser && !Identity.CMSUser.MallIDList.Contains(searchModel.MallId))
            {
                throw new McPayMpException(ResponseCode.NotHasAuthorization);
            }

            var trupleItem = await Service.GetOrders(searchModel, pageIndex, pageSize);
            var list = trupleItem.Item1;
            ViewBag.list = list;
            ViewBag.pager = new Pager().GetJumperForAjax(pageIndex, pageSize, trupleItem.Item2, jsFunc + "({0})");
            return View();
        }

        public async Task<ActionResult> Check(string id)
        {
            var order = await Service.GetOrder(id);
            ViewBag.Entity = order;
            return View();
        }

        public async Task<JsonResult> OrderExport(OfflineOrderSearchModel searchModel)
        {

            if (Identity.CMSUser == null || Identity.CMSUser.ID <= 0 || searchModel.MallId <= 0)
            {
                return Json(new { success = false, mess = "查询条件错误" });
            }
            //判断商场权限
            if (Identity.CMSUser.IdentityType != CMSUserType.InnerUser && !Identity.CMSUser.MallIDList.Contains(searchModel.MallId))
            {
                return Json(new { success = false, mess = "没有此权限" });
            }

            var minute = 0;
            if (!Int32.TryParse(WebConfig.Search_Minute, out minute))
                minute = 30;
            var isExists = await exportTaskSer.IsExists(mallid: searchModel.MallId, uid: Identity.CMSUser.ID, exportType: ExportTaskType.OfflineOrder, minute: minute, FilterExp: JsonConvert.SerializeObject(searchModel));
            if (isExists)
            {
                return Json(new { success = true, mess = minute + "分钟内已下载过" });
            }
            else
            {
                ExportTask exportTask = new ExportTask();
                exportTask.ExportTaskType = ExportTaskType.OfflineOrder;
                exportTask.FilterExp = JsonConvert.SerializeObject(searchModel);
                exportTask.MallID = searchModel.MallId;
                exportTask.Status = ExportTaskStatus.Queue;
                exportTask.UID = Identity.CMSUser.ID;
                await exportTaskSer.InsertAsync(entity: exportTask);
                return Json(new { success = true, mess = "请等待一段时间后去下载页面下载" });
            }

        }
        public async Task<JsonResult> RefundExport(OfflineRefundSearchModel searchModel)
        {
            if (Identity.CMSUser == null || Identity.CMSUser.ID <= 0 || searchModel.MallId <= 0)
            {
                return Json(new { success = false, mess = "查询条件错误" });
            }
            //判断商场权限
            if (Identity.CMSUser.IdentityType != CMSUserType.InnerUser && !Identity.CMSUser.MallIDList.Contains(searchModel.MallId))
            {
                return Json(new { success = false, mess = "没有此权限" });
            }

            var minute = 0;
            if (!Int32.TryParse(WebConfig.Search_Minute, out minute))
                minute = 30;
            var isExists = await exportTaskSer.IsExists(mallid: searchModel.MallId, uid: Identity.CMSUser.ID, exportType: ExportTaskType.OfflineRefund, minute: minute, FilterExp: JsonConvert.SerializeObject(searchModel));
            if (isExists)
            {
                return Json(new { success = true, mess = minute + "分钟内已下载过" });
            }
            else
            {
                ExportTask exportTask = new ExportTask();
                exportTask.ExportTaskType = ExportTaskType.OfflineRefund;
                exportTask.FilterExp = JsonConvert.SerializeObject(searchModel);
                exportTask.MallID = searchModel.MallId;
                exportTask.Status = ExportTaskStatus.Queue;
                exportTask.UID = Identity.CMSUser.ID;
                await exportTaskSer.InsertAsync(entity: exportTask);
                return Json(new { success = true, mess = "请等待一段时间后去下载页面下载" });
            }

        }
        public ActionResult RefundList()
        {
            return View();
        }

        public async Task<ActionResult> RefundListView(OfflineRefundSearchModel searchModel, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            //判断商场权限
            if (Identity.CMSUser.IdentityType != CMSUserType.InnerUser && !Identity.CMSUser.MallIDList.Contains(searchModel.MallId))
            {
                throw new McPayMpException(ResponseCode.NotHasAuthorization);
            }

            var trupleItem = await Service.GetRefunds(searchModel, pageIndex, pageSize);
            var list = trupleItem.Item1;
            ViewBag.list = list;
            ViewBag.pager = new Pager().GetJumperForAjax(pageIndex, pageSize, trupleItem.Item2, jsFunc + "({0})");
            return View();
        }
    }
}