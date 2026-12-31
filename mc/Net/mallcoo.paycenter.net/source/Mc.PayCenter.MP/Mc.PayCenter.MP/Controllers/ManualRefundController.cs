using Mc.MPUserIdentity.Code;
using Mc.MPUserIdentity.Enum;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Models;
using Mc.PayCenter.Enum;
using Mc.PayCenter.MP.Filters;
using Mc.PayCenter.MP.Models.ManualRefund;
using Mc.PayCenter.MP.Util;
using Mc.PayCenter.Repository;
using Mc.PayCenter.Service;
using Mc.PayCenter.Service.DICT;
using Mc.PayCenter.Util;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;
using System.Text;
using System.Web;

namespace Mc.PayCenter.MP.Controllers
{
    /// <summary>
    /// 手动退款单处理控制器
    /// </summary>
    [CheckPermission(PayCenterPermissionList.OrdersExport)]
    public class ManualRefundController : BaseController
    {
        static ManualRefundService _service = GlobalAppContext.ServiceProvider.GetRequiredService<ManualRefundService>();
        /// <summary>
        /// 任务
        /// </summary>
        private ExportTaskService exportTaskSer = new ExportTaskService();
        private PayChannelService payChannelService = new PayChannelService();

        public ActionResult Index()
        {
            return null;
        }

        // GET: ManualRefund
        public async Task<ActionResult> List(long mallId)
        {
            ViewBag.MallID = mallId;
            ViewBag.PayChannels = await PayCenter_DICT.GetChannelsByMallId(mallId);
            return View();
        }
        /// <summary>
        /// 数据
        /// </summary>
        /// <param name="searchModel">搜索实体</param>
        /// <param name="jsFunc">方法</param>
        /// <param name="pageIndex">第几页</param>
        /// <param name="pageSize">每页数据多少</param>
        /// <returns></returns>
        public async Task<ActionResult> ListView(ManualRefundSearchModel searchModel, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            //判断商场权限
            if (Identity.CMSUser.IdentityType != CMSUserType.InnerUser && !Identity.CMSUser.MallIDList.Contains(searchModel.MallId))
            {
                throw new McPayMpException(ResponseCode.NotHasAuthorization);
            }

            var tupleItem = await _service.GetPage(searchModel.State, searchModel.Id, searchModel.OrderNo, searchModel.TransactionId, "", searchModel.Channel,
                searchModel.MallId, pageIndex, pageSize);
            var list = tupleItem.Item1;
            if (list.Count > 0)
            {
                //支付渠道信息
                ViewBag.channelInfoList = await payChannelService.GetAllChannelInfos();
            }
            ViewBag.list = list;
            ViewBag.pager = new Pager().GetJumperForAjax(pageIndex, pageSize, tupleItem.Item2, jsFunc + "({0})");
            return View();
        }

        public async Task<JsonResult> ProcessManualRefund(ManualRefundProcessModel model)
        {
            try
            {
                var ids = model.Ids.Split(',');

                if (ids == null || ids.Length <= 0)
                {
                    return Json(new { Code = Enum.Code.ParameterError, Message = Code.ParameterError.Description() });
                }
                var manualRefundOrderList= await _service.GetManualRefundOrderListByIds(ids);
                if (manualRefundOrderList == null || manualRefundOrderList.Count <= 0)
                {
                    return Json(new { Code = Enum.Code.Failure, Message = "数据不存在" });
                }
                List<long> mallIds = manualRefundOrderList.Select(p => p.MallID).Distinct().ToList();
                //判断商场权限
                if (Identity.CMSUser.IdentityType != CMSUserType.InnerUser && !mallIds.All(p=> Identity.CMSUser.MallIDList.Contains(p)))
                {
                    throw new McPayMpException(ResponseCode.NotHasAuthorization);
                }
                var user = Identity.CMSUser;
                await _service.ProcessManualRefund(manualRefundOrderList, model.Remark, model.IsProcessed, user.ID, user.NickName,
                    model.ProcessTime, model.TransactionId, model.RefundChannel, model.RefundSellerId, model.ReciveAccount);
                return Json(new { Code = Enum.Code.Success, Message = Enum.Code.Success.GetDescription() });
            }
            catch (Exception ex)
            {
                return Json(new { Code = Enum.Code.Failure, Message = ex.Message });
            }

        }

        public async Task<ActionResult> UnProcessDownload(long mallId)
        {
            var channelInfo = await payChannelService.GetAllChannelInfos();
            var sw = await _service.UnProcessManualRefund(mallId, channelInfo);
            var channelInfoList = await payChannelService.GetAllChannelInfos();
            ExportByWeb(sw.GetBuffer(), $"待处理退款单_{mallId}.xls");
            return null;
        }
        public async Task<ActionResult> ProcessResultDownload(long taskId)
        {
            var sw = await _service.ProcessResult(taskId);
            ExportByWeb(sw.GetBuffer(), "手动处理退款单结果.xls");
            return null;
        }
        public ActionResult TaskList(long mallId)
        {
            ViewBag.MallID = mallId;
            return View();
        }
        /// <summary>
        /// 数据
        /// </summary>
        /// <param name="mallId">商场ID</param>
        /// <param name="jsFunc">方法</param>
        /// <param name="pageIndex">第几页</param>
        /// <param name="pageSize">每页数据多少</param>
        /// <returns></returns>
        public async Task<ActionResult> TaskListView(long mallId, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {

            //判断商场权限
            if (Identity.CMSUser.IdentityType != CMSUserType.InnerUser && !Identity.CMSUser.MallIDList.Contains(mallId))
            {
                throw new McPayMpException(ResponseCode.NotHasAuthorization);
            }

            var tupleItem = await _service.GetTask(mallId, pageIndex, pageSize);
            var list = tupleItem.Item1;
            ViewBag.list = list;
            ViewBag.pager = new Pager().GetJumperForAjax(pageIndex, pageSize, tupleItem.Item2, jsFunc + "({0})");
            return View();
        }
        [HttpPost]
        public async Task<JsonResult> UploadTask()
        {
            try
            {
                long mallId = 0;
                if (RouteData.Values.ContainsKey("id"))
                {
                    var id = RouteData.Values["id"].ToString();
                    if (!long.TryParse(id, out mallId))
                        mallId = MallID;
                }
                if (mallId == 0)
                    return Json(new { Code = 0, Message = "未找商场ID" });
                //判断商场权限
                if (Identity.CMSUser.IdentityType != CMSUserType.InnerUser && !Identity.CMSUser.MallIDList.Contains(mallId))
                {
                    return Json(new { Code = 0, Message = ResponseCode.NotHasAuthorization.Description() });
                }
                var upLoadFile = Request.Form.Files["Filedata"];
                if (upLoadFile == null)
                    return Json(new { Code = 0, Message = "未找到文件" });
                var user = Identity.CMSUser;
                await _service.CreateManualTask(upLoadFile.OpenReadStream(), user.ID, user.NickName, mallId);
                return Json(new { Code = 1, Message = "Ok" });
            }
            catch (Exception)
            {
                return Json(new { Code = 0, Message = "上传文件不正确" });
            }
        }
        [HttpPost]
        public async Task<ActionResult> ReRefund(string[] ids)
        {
            try
            {
                if (ids == null || !ids.Any())
                    return Json(new { Code = -1, Message = "请选择需要重新退款的订单" });
                var user = Identity.CMSUser;


                var manualRefundOrderList = await _service.GetManualRefundOrderListByIds(ids);
                if (manualRefundOrderList == null || manualRefundOrderList.Count <= 0)
                {
                    return Json(new { Code = 1, Message = "退款订单不存在" });
                }
                List<long> mallIds = manualRefundOrderList.Select(p => p.MallID).Distinct().ToList();
                //判断商场权限
                if (Identity.CMSUser.IdentityType != CMSUserType.InnerUser && !mallIds.All(p => Identity.CMSUser.MallIDList.Contains(p)))
                {
                    throw new McPayMpException(ResponseCode.NotHasAuthorization);
                }
                var sb = new StringBuilder();
                foreach (var id in ids)
                {
                    try
                    {
                        var result = await _service.ReRefund(id, user.ID, user.NickName);
                        var msg = string.IsNullOrEmpty(result) ? "处理成功" : result;
                        sb.Append($"<p>{id}:{msg}</p>");
                    }
                    catch (Exception ex)
                    {
                        sb.Append($"<p>{id}:{ex.Message}</p>");
                    }
                }

                return Json(new { Code = 1, Message = sb.ToString() });
            }
            catch (Exception ex)
            {
                return Json(new { Code = -1, Message = ex.Message });
            }
        }

        /// <summary>
        /// 用于Web导出
        /// </summary>
        /// <param name="buffer">源DataTable</param>
        /// <param name="strFileName">文件名</param>
        private void ExportByWeb(byte[] buffer, string strFileName)
        {
            var curContext =System.Web.HttpContext.Current;
            // 设置编码和附件格式
            curContext.Response.ContentType = "application/vnd.ms-excel";
            curContext.Response.ContentEncoding = Encoding.UTF8;
            curContext.Response.Charset = "";
            curContext.Response.AppendHeader("Content-Disposition",
                "attachment;filename=" + HttpUtility.UrlEncode(strFileName, Encoding.UTF8));
            curContext.Response.BinaryWrite(buffer);
            curContext.Response.End();
        }

        /// <summary>
        /// 下载未处理手动退款单
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="id"></param>
        /// <param name="payTarget"></param>
        /// <param name="orderNo"></param>
        /// <param name="refundSeller"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> ManualRefundOrderExport(SearchManualRefundOrderModel searchModel)
        {
            if (Identity.CMSUser != null && Identity.CMSUser.ID > 0 && searchModel.MallID > 0)
            {
                //判断商场权限
                if (Identity.CMSUser.IdentityType != CMSUserType.InnerUser && !Identity.CMSUser.MallIDList.Contains(searchModel.MallID))
                {
                    return Json(new { success = false, mess = "没有此权限" });
                }

                //目前只支持下载未处理
                searchModel.DisposeState = ManualRefundState.Processing;
                var minute = WebConfig.Search_Minute;
                if (CheckLoginUtil.IsInt(minute))
                {
                    var _minute = Convert.ToInt32(minute);
                    var isExists = await exportTaskSer.IsExists(mallid: searchModel.MallID, uid: Identity.CMSUser.ID, exportType: ExportTaskType.ManualRefundFlowList, minute: _minute, FilterExp: searchModel.ToJson());
                    if (isExists)
                    {
                        return Json(new { success = true, mess = _minute + "分钟内已下载过" });
                    }
                    else
                    {
                        ExportTask exportTask = new ExportTask();
                        exportTask.ExportTaskType = ExportTaskType.ManualRefundOrderList;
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


    }
}