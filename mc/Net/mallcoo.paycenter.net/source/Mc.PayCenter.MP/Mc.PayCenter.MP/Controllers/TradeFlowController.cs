using Mc.MPUserIdentity.Enum;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Enum;
using Mc.PayCenter.MP.Filters;
using Mc.PayCenter.MP.Util;
using Mc.PayCenter.Service;
using Mc.PayCenter.Service.DICT;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Mc.PayCenter.MP.Controllers
{
    /// <summary>
    /// 成功交易流水
    /// </summary>
    [CheckPermission(PayCenterPermissionList.OrdersExport)]
    public class TradeFlowController : BaseController
    {
        /// <summary>
        /// 交易成功流水
        /// </summary>
        private TradeFlowService tradFlowSer = new TradeFlowService();

        /// <summary>
        /// 应用类型
        /// </summary>
        private AppAccountService appAcountSer = AppAccountService.Instance;

        /// <summary>
        /// 任务
        /// </summary>
        private ExportTaskService exportTaskSer = new ExportTaskService();

        /// <summary>
        /// 支付渠道
        /// </summary>
        private PayChannelService _channelService = new PayChannelService();
        /// <summary>
        /// 查询列表
        /// </summary>
        /// <returns></returns>
        public async Task<ActionResult> List(long mallId)
        {
            ViewBag.MallID = mallId;
            ViewBag.AppAccountList = await appAcountSer.GetMallAppAccountList(mallId);
            ViewBag.PayChannels = await PayCenter_DICT.GetChannelsByMallId(mallId);
            return View();
        }     

        /// <summary>
        /// 数据
        /// </summary>
        /// <param name="searchModel">交易成功流水实体</param>
        /// <param name="jsFunc">方法</param>
        /// <param name="pageIndex">第几页</param>
        /// <param name="pageSize">每页数据多少</param>
        /// <returns></returns>
        public async Task<ActionResult> ListView(Mc.PayCenter.Entity.Models.SearchTradeFlowModel searchModel,string jsFunc,int pageIndex=1,int pageSize=10)
        {
            //判断商场权限
            if (Identity.CMSUser.IdentityType != CMSUserType.InnerUser && !Identity.CMSUser.MallIDList.Contains(searchModel.MallID))
            {
                throw new McPayMpException(ResponseCode.NotHasAuthorization);
            }
            var tupleItem = tradFlowSer.GetList_Sync(mallid: searchModel.MallID, id: searchModel.ID, payOrderId: searchModel.PayOrderId, channel: searchModel.Channel,transactionId:searchModel.TransactionId, payTarget: searchModel.PayTarget,startTradeTime:searchModel.StartTradeTime,endTradeTime:searchModel.EndTradeTime, pageIndex: pageIndex, pageSize: pageSize);
            var list = tupleItem.Item1;

            if (list.Count > 0)
            {
                //查询应用类型数据
                var idlist = list.Select(x => x.PayTarget).ToList();
                ViewBag.appAcountList = await appAcountSer.GetListByIDList_Async(idlist: idlist);
                //支付渠道信息
                ViewBag.channelInfoList = await _channelService.GetAllChannelInfos();
            }

            ViewBag.list = list;
            ViewBag.pager = new Pager().GetJumperForAjax(pageIndex, pageSize, tupleItem.Item2, jsFunc + "({0})");
            return View();
        }


        /// <summary>
        /// 成功交易流水下载
        /// </summary>
        /// <param name="searchModel">支付单实体</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> TradeFlowExport(Mc.PayCenter.Entity.Models.SearchTradeFlowModel refundModel)
        {
            if (Identity.CMSUser != null && Identity.CMSUser.ID > 0 && refundModel.MallID > 0)
            {
                //判断商场权限
                if (Identity.CMSUser.IdentityType != CMSUserType.InnerUser && !Identity.CMSUser.MallIDList.Contains(refundModel.MallID))
                {
                    return Json(new { success = false, mess = "没有此权限" });
                }

                var minute = WebConfig.Search_Minute;
                if (CheckLoginUtil.IsInt(minute))
                {
                    var _minute = Convert.ToInt32(minute);
                    var isExists = await exportTaskSer.IsExists(mallid: refundModel.MallID, uid: Identity.CMSUser.ID, exportType: ExportTaskType.TradeFlowList, minute: _minute, FilterExp: JsonConvert.SerializeObject(refundModel));
                    if (isExists)
                    {
                        return Json(new { success = true, mess = _minute + "分钟内已下载过" });
                    }
                    else
                    {
                        ExportTask exportTask = new ExportTask();
                        exportTask.ExportTaskType = ExportTaskType.TradeFlowList;
                        exportTask.FilterExp = JsonConvert.SerializeObject(refundModel);
                        exportTask.MallID = refundModel.MallID;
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