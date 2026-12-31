using Mc.MPUserIdentity.Enum;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Models;
using Mc.PayCenter.Enum;
using Mc.PayCenter.MP.Filters;
using Mc.PayCenter.MP.Util;
using Mc.PayCenter.Service;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;

namespace Mc.PayCenter.MP.Controllers
{
    [CheckPermission(PayCenterPermissionList.OrdersExport)]
    public class ManualRefundFlowController : BaseController
    {
        /// <summary>
        /// 手动退款流水
        /// </summary>
        private static ManualRefundFlowService manualRefundFlowSer = new ManualRefundFlowService();

        /// <summary>
        /// 应用类型
        /// </summary>
        private AppAccountService appAcountSer = AppAccountService.Instance;

        /// <summary>
        /// 任务
        /// </summary>
        private ExportTaskService exportTaskSer = new ExportTaskService();

        /// <summary>
        /// 手动退款流水列表
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public async Task<ActionResult> List(long mallId)
        {
            ViewBag.AppAccountList = await appAcountSer.GetMallAppAccountList(mallId);
            ViewBag.mallID = mallId;
            return View();
        }

        /// <summary>
        /// 查询列表
        /// </summary>
        /// <param name="id">退款单号</param>
        /// <param name="mallID">商场ID</param>
        /// <param name="payTarget">应用ID</param>
        /// <param name="orderNo">支付单号</param>
        /// <param name="refundSeller">退款账号</param>
        /// <param name="pageIndex">第几页</param>
        /// <param name="pageSize">每页数据多少</param>
        /// <returns>手动退款单流水列表</returns>
        public async Task<ActionResult> ListView(SearchManualRefundFlowModel searchModel, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            //判断商场权限
            if (Identity.CMSUser.IdentityType != CMSUserType.InnerUser && !Identity.CMSUser.MallIDList.Contains(searchModel.MallID))
            {
                throw new McPayMpException(ResponseCode.NotHasAuthorization);
            }

            var itemTuple =await manualRefundFlowSer.GetList_Async(id: searchModel.ID, mallID: searchModel.MallID, payTarget: searchModel.PayTarget, orderNo: searchModel.OrderNo, refundSeller: searchModel.RefundSeller,transactionId:searchModel.RefundTransactionId, pageIndex: pageIndex, pageSize: pageSize);
            
            var list = itemTuple.Item1;

            if (list.Count > 0)
            {
                //查询应用类型数据
                var idlist = list.Select(x => x.AppId).ToList();
                ViewBag.appAcountList = await appAcountSer.GetListByIDList_Async(idlist: idlist);
            }


            ViewBag.list = list;
            ViewBag.pager = new Pager().GetJumperForAjax(pageIndex, pageSize, itemTuple.Item2, jsFunc + "({0})");

            return View();
        }

        /// <summary>
        /// 手动退款单流水
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="id"></param>
        /// <param name="payTarget"></param>
        /// <param name="orderNo"></param>
        /// <param name="refundSeller"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> ManualRefundFlowExport(SearchManualRefundFlowModel searchModel)
        {
            if (Identity.CMSUser != null && Identity.CMSUser.ID > 0 && searchModel.MallID > 0)
            {
                //判断商场权限
                if (Identity.CMSUser.IdentityType != CMSUserType.InnerUser && !Identity.CMSUser.MallIDList.Contains(searchModel.MallID))
                {
                    return Json(new { success = false, mess = "没有此权限" });
                }

                var minute = WebConfig.Search_Minute;
                if (IsInt(minute))
                {
                    var _minute = Convert.ToInt32(minute);
                    var isExists = await exportTaskSer.IsExists(mallid: searchModel.MallID, uid: Identity.CMSUser.ID, exportType: ExportTaskType.ManualRefundFlowList, minute: _minute, FilterExp: searchModel.ToJson());
                    if (isExists)
                    {
                        return Json(new { success = true, mess = _minute + "分钟内已下载过" });
                    }else
                    {
                        ExportTask exportTask = new ExportTask();
                        exportTask.ExportTaskType = ExportTaskType.ManualRefundFlowList;
                        exportTask.FilterExp = searchModel.ToJson();
                        exportTask.MallID = searchModel.MallID;
                        exportTask.Status = ExportTaskStatus.Queue;
                        exportTask.UID = Identity.CMSUser.ID;
                        await exportTaskSer.InsertAsync(entity: exportTask);
                        return Json(new { success = true, mess = "请等待一段时间后去下载页面下载" });
                    }
                }
                else
                {
                    return Json(new { success = false, mess = "配置文件分钟设置错误,请联系管理员" });
                }
            }
            else
            {
                return Json(new { success = false, mess = "查询条件错误" });
            }
        }


        /// <summary>
        /// 判断是否Int类型
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        private bool IsInt(string value)
        {
            return System.Text.RegularExpressions.Regex.IsMatch(value, @"^[+-]?\d*$");
        }

    }
}