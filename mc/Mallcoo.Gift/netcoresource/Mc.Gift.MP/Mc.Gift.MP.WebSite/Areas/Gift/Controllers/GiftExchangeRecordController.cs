using Mc.Gift.MP.WebSite.Controllers;
using Mc.Gift.MP.WebSite.Filters;
using Mc.Gift.MP.WebSite.Util;
using Mc.Gift.MP.Business;
using Mc.Gift.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Gift.MP.WebSite.Areas.Gift.Controllers
{
    public class GiftExchangeRecordController : BaseController
    {
        #region 获取礼品兑换记录列表
        /// <summary>
        /// 获取礼品兑换记录列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="GID">礼品ID</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.GiftExchangeRecordList)]
        public ActionResult List(long mallID,long? GID,long? groupID)
        {
            // 重定向
            return RedirectToAction("List", "GiftOrder", new { mallID = mallID, GID = GID, groupID });
            ViewBag.mallID = mallID;
            ViewBag.GID = GID;
            return View();
        }

        /// <summary>
        /// 礼品兑换记录查询
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="keyword"></param>
        /// <param name="StartTime"></param>
        /// <param name="EndTime"></param>
        /// <param name="jsFunc"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <param name="selectTab">订单1  兑换记录2</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.GiftExchangeRecordList)]
        public async Task<PartialViewResult> ListView(long mallID,long? GID, string keyword, DateTime? StartTime, DateTime? EndTime, OrderRecordStatus? status, OrderStatus? orderStatus, GiftType? giftType, string jsFunc,string sortBy, string sortDirection, int pageIndex = 1, int pageSize = 10,int selectTab =1)
        {
            try
            {
                if(selectTab == 2)
                {
                    var list = GiftExchangeRecordBussiness.GetGiftInfoList(mallID, GID, StartTime, EndTime, keyword, status, giftType, sortBy, sortDirection, pageIndex, pageSize);
                    var count = GiftExchangeRecordBussiness.GetGiftInfoListCount(mallID, GID, StartTime, EndTime, keyword, status, giftType);
                    await Task.WhenAll(list, count);

                    ViewBag.pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)count.Result, jsFunc + "({0})");
                    ViewBag.MallID = mallID;
                    ViewBag.SortBy = sortBy;
                    ViewBag.sortDirection = sortDirection;
                    return PartialView(list.Result);
                }
                else
                {
                    var orderlist = await GiftOrderBussiness.GetGiftOrderList(mallID, GID, StartTime, EndTime, keyword, orderStatus,null,null, giftType, sortBy, sortDirection, pageIndex, pageSize);
                    ViewBag.pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)orderlist.Item1, jsFunc + "({0})");
                    ViewBag.MallID = mallID;
                    ViewBag.SortBy = sortBy;
                    ViewBag.sortDirection = sortDirection;
                    return PartialView("OrderListView",orderlist.Item2);
                }
            }
            catch (Exception ex)
            {
                return PartialView(null);
            }
        }
        #endregion

        ///// <summary>
        ///// 导出excel
        ///// </summary>
        ///// <param name="mallID"></param>
        ///// <param name="GID"></param>
        ///// <param name="keyword"></param>
        ///// <param name="StartTime"></param>
        ///// <param name="EndTime"></param>
        ///// <param name="status"></param>
        ///// <returns></returns>
        //public async Task<JsonResult> RecordExport(long mallID, long? GID, string keyword, DateTime? StartTime, DateTime? EndTime, OrderRecordStatus? status)
        //{
        //    try
        //    {
        //        // 导出至excel
        //        var task = GiftExchangeRecordBussiness.Export(mallID, GID, StartTime, EndTime, keyword, status, Identity.CMSUser.ID, Identity.CMSUser.Name);
        //        var taskResult = Mc.Park.OrderExportService.Thrift.Rpc.OrderExportServiceProxy.ExportTask(task);
        //        if (taskResult.Code == 0)
        //        {
        //            var taskId = taskResult.Result;
        //            return JsonResult(new { success = true, tid = taskId });
        //        }

        //        return JsonResult(new
        //        {
        //            success = false,
        //            err = taskResult.Description
        //        });
        //    }
        //    catch (Exception ex)
        //    {
        //        return JsonResult(new { success = false, err = ex.Message });
        //    }

        //}

        //#region 获取礼品兑换记录下载列表
        ///// <summary>
        ///// 获取礼品兑换记录下载列表
        ///// </summary>
        ///// <param name="mallID"></param>
        ///// <param name="ID">下载ID</param>
        ///// <returns></returns>
        //[CheckPermission(PermissionList.RecordDownLoadList)]
        //public ActionResult DownLoadList(long mallID, string bussinessName = "GiftOrderExport")
        //{
        //    var result = Mc.Park.OrderExportService.Thrift.Rpc.OrderExportServiceProxy.ExportTaskList(mallID, bussinessName, -1,pageSize:20);
        //    if(result.Code == 0)
        //    {
        //        var taskListArray = Newtonsoft.Json.Linq.JArray.Parse(result.Result);
                
        //        return View(taskListArray);
        //    }
        //    return View();
        //}
        //#endregion

        /// <summary>
        /// 操作日志
        /// </summary>
        /// <param name="rid"></param>
        /// <returns></returns>
        public async Task<ActionResult> RecordLogView(long rid)
        {
            var recordLog = await GiftExchangeRecordLogBusiness.GetRecordLogByRID(rid);
            return View(recordLog);
        }
    }
}