using Mc.MPUserIdentity.Enum;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Enum;
using Mc.PayCenter.MP.Filters;
using Mc.PayCenter.MP.Models;
using Mc.PayCenter.MP.Models.RefundOrder;
using Mc.PayCenter.MP.Util;
using Mc.PayCenter.Service;
using Mc.PayCenter.Service.DICT;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;

namespace Mc.PayCenter.MP.Controllers
{
    /// <summary>
    /// 退款单
    /// </summary>
    [CheckPermission(PayCenterPermissionList.OrdersExport)]
    public class RefundOrderController : BaseController
    {
        /// <summary>
        /// 退款单Service
        /// </summary>
        private RefundOrderService refunOrderSer = new RefundOrderService();
        private SubsidyService subsidyService = new SubsidyService();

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
        /// 列表
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="orderNo">订单号</param>
        /// <returns></returns>
        public async Task<ActionResult> List(long mallId, string orderNo = "",string refundOrderId = "")
        {
            ViewBag.mallID = mallId;
            ViewBag.AppAccountList = await appAcountSer.GetMallAppAccountList(mallId);
            ViewBag.PayChannels = await PayCenter_DICT.GetChannelsByMallId(mallId);
            ViewBag.RefundOrderId = refundOrderId;
            ViewBag.OrderNo = orderNo;
            return View();
        }

        /// <summary>
        /// 列表数据
        /// </summary>
        /// <param name="refundModel">退款单实体</param>
        /// <param name="jsFunc">方法</param>
        /// <param name="pageIndex">第几页</param>
        /// <param name="pageSize">每页数据</param>
        /// <returns></returns>
        public async Task<ActionResult> ListView(SearchRefundOrderModel refundModel, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {

            //判断商场权限
            if (Identity.CMSUser.IdentityType != CMSUserType.InnerUser && !Identity.CMSUser.MallIDList.Contains(refundModel.MallID))
            {
                throw new McPayMpException(ResponseCode.NotHasAuthorization);
            }

            var tupleItem = refunOrderSer.GetList_Sync(mallId: refundModel.MallID, id: refundModel.ID, refundno: refundModel.RefundNo, orderno: refundModel.OrderNo, payOrderId: refundModel.PayOrderId, 
                state: refundModel.RefundState, channel: refundModel.Channel, refundType: refundModel.RefundType, payTarget: refundModel.PayTarget, refundTransaction: refundModel.RefundTransaction,
                startCreateTime:refundModel.StartCreateTime,endCreateTime:refundModel.EndCreateTime,pageIndex: pageIndex, pageSize: pageSize);

            var list = tupleItem.Item1;

            if (list.Count > 0)
            {
                //查询应用类型数据
                var idlist = list.Select(x => x.PayTarget).ToList();
                ViewBag.appAcountList = await appAcountSer.GetListByIDList_Async(idlist: idlist);
                //根据退款单查询补差退回订单，这个接口很慢
                ViewBag.SubsidyReturnOrderList = await subsidyService.GetSubsidyReturnOrderList(list.Select(l => l.Id).ToList());
                //支付渠道信息
                ViewBag.channelInfoList = await _channelService.GetAllChannelInfos();
            }
            ViewBag.list = list;
            ViewBag.pager = new Pager().GetJumperForAjax(pageIndex, pageSize, tupleItem.Item2, jsFunc + "({0})");

            return View();
        }

        /// <summary>
        /// 查看
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<ActionResult> Check(string id)
        {
            var entity = refunOrderSer.Get_Sync(id: id);
            if (entity != null && entity.PayTarget > 0)
            {
                ViewBag.RefundOrderExtend = await refunOrderSer.GetRefundOrderExtend(id);
                ViewBag.AppAcount = await appAcountSer.GetById(id: entity.PayTarget);
                ViewBag.PayChannels = await PayCenter_DICT.GetChannelsByMallId(entity.MallId);
                ViewBag.SubsidyReturnOrder = await subsidyService.GetSubsidyReturnOrder(id);
                ViewBag.SubsidyOrder = await subsidyService.GetSubsidyOrder(entity.PayOrderId);

                if (entity.Channel > 0)
                {
                    var channels = await _channelService.GetAllChannelInfos();
                    var payChannelInfo = channels.Where(p => p.EnumValue == entity.Channel).FirstOrDefault();
                    ViewBag.PayChannelName = payChannelInfo != null ? payChannelInfo.DetailName : "";
                }
            }
            ViewBag.Entity = entity;
            return View();
        }

        /// <summary>
        /// 重试补差退回
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> RertySubsidyReturn(string subsidyReturnOrderId)
        {
            ResponseModel responseModel = new ResponseModel()
            {
                Code = 1,
                Message = "成功"
            };
            bool result = await subsidyService.RertySubsidyReturn(subsidyReturnOrderId);
            if (!result)
            {
                responseModel.Code = -1;
                responseModel.Message = "重试补差失败";
            }
            return Json(responseModel);
        }


        /// <summary>
        /// 退款单下载
        /// </summary>
        /// <param name="searchModel">支付单实体</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> RefundOrdersExport(Mc.PayCenter.Entity.Models.SearchRefundOrderModel refundModel)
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
                    var isExists = await exportTaskSer.IsExists(mallid: refundModel.MallID, uid: Identity.CMSUser.ID, exportType: ExportTaskType.RefundOrderList, minute: _minute, FilterExp: refundModel.ToJson());
                    if (isExists)
                    {
                        return Json(new { success = true, mess = _minute + "分钟内已下载过" });
                    }
                    else
                    {
                        ExportTask exportTask = new ExportTask();
                        exportTask.ExportTaskType = ExportTaskType.RefundOrderList;
                        exportTask.FilterExp = refundModel.ToJson();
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