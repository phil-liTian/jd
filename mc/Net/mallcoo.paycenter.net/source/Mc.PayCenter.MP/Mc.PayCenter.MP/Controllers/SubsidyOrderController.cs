using Mc.MPUserIdentity.Enum;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Enum;
using Mc.PayCenter.MP.Filters;
using Mc.PayCenter.MP.Models;
using Mc.PayCenter.MP.Service;
using Mc.PayCenter.MP.Util;
using Mc.PayCenter.Service;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Mc.PayCenter.MP.Controllers
{
    [CheckPermission(PayCenterPermissionList.OrdersExport)]
    public class SubsidyOrderController : BaseController
    {
        private SubsidyService subsidyService = new SubsidyService();
        private PlatformAccountService platformAccountService = new PlatformAccountService();
        private PaymentOrderService paymentOrderService = new PaymentOrderService();
        private ExportTaskService exportTaskSer = new ExportTaskService();
        private RefundOrderService refundOrderService = new RefundOrderService();


        /// <summary>
        /// 补差订单表
        /// </summary>
        /// <returns></returns>
        public ActionResult List(long mallId)
        {
            return View();
        }


        /// <summary>
        /// 获取补差订单数据
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> GetOrderList(SubsidyOrderListRequest reqeust)
        {
            ResponseModelOld<SubsidyOrderListModel> result = new ResponseModelOld<SubsidyOrderListModel>()
            {
                Code = 1,
                Data = new SubsidyOrderListModel()
                {
                    OrderList = new PayCenter.Util.Pager<SubsidyOrderEntity>()
                    {
                        Data = new List<SubsidyOrderEntity>(),
                        PageIndex = reqeust.Pager.PageIndex,
                        PageSize = reqeust.Pager.PageSize,
                        TotalCount = 0
                    }
                }
            };

            SubsidyOrder condition = new SubsidyOrder()
            {
                ID = reqeust.SubsidyId,
                SubsidyOrderNo = reqeust.SubsidyOrderNo,
                PayOrderId = reqeust.PayOrderId,
                SubMchId = reqeust.MchId,
                MallId = reqeust.MallId
            };
            var pager = await subsidyService.GetSubsidyOrderList(condition, reqeust.Pager.PageIndex, reqeust.Pager.PageSize, reqeust.Status, reqeust.StartCreateTime, reqeust.EndCreateTime);
            var payOrderExtends = await paymentOrderService.GetOrderExtenList_Async(pager.Data.Select(l => l.PayOrderId).Distinct().ToList());

            var payOrderIdList = pager.Data.Select(x => x.PayOrderId).ToList();
            //获取支付订单列表
            List<PaymentOrder> payOrderList = paymentOrderService.GetListByOrderIds(payOrderIdList);
            
            var refundOrderList = refundOrderService.GetListByOrderIds(pager.Data.Select(l => l.PayOrderId).Distinct().ToList());

            foreach (var subsidyOrder in pager.Data)
            {
                var payOrderExtend = payOrderExtends.FirstOrDefault(l => l.ID == subsidyOrder.PayOrderId) ?? new PayOrderExtend();
                var payOrder = payOrderList.FirstOrDefault(l => l.Id == subsidyOrder.PayOrderId);
                bool isAllRefund = false;
                if (payOrder != null && refundOrderList.Where(p => p.PayOrderId == subsidyOrder.PayOrderId && p.State == Enum.RefundState.Refunded).Sum(x => x.RefundAmount) == payOrder.Amount)
                {
                    isAllRefund = true;
                }
                //渠道不能补差或者退款完成并且结算中心补差状态为补差失败
                bool isNotSupportRetrySubsidy = (subsidyOrder.PayChannelSubsidy != null && subsidyOrder.PayChannelSubsidy.SubsidiesStatus == SubsidiesStatus.FAIL && subsidyOrder.PayChannelSubsidy.Code.Trim() == "INVALID_REQUEST" && subsidyOrder.PayChannelSubsidy.Message.Trim() == "对应的订单不能补差")
                    || (isAllRefund && subsidyOrder.SettlementSubsidy.SubsidyDataStatus == SubsidyDataStatus.Fail);

                if (isNotSupportRetrySubsidy && subsidyOrder.SharingChannel == PayChannel.AllInSharing)
                {
                    isNotSupportRetrySubsidy = false;
                }
                result.Data.OrderList.Data.Add(new SubsidyOrderEntity()
                {
                    Amount = subsidyOrder.Amount,
                    CanReturnSubsidyAmount = payOrderExtend.SubsidyExtend.SubsidyReturnableAmonut,
                    ChannelSubsidyState = (int)subsidyOrder.PayChannelSubsidy.SubsidiesStatus,
                    ChannelSubsidyStateDescription = subsidyOrder.PayChannelSubsidy.Message ?? "",
                    MchId = subsidyOrder.SPMchNo,
                    PayOrderId = subsidyOrder.PayOrderId,
                    SettleSubsidyState = subsidyOrder.SharingChannel == PayChannel.AllInSharing ? (int)subsidyOrder.SubsidyCombineStatus : (int)subsidyOrder.SettlementSubsidy.SubsidyDataStatus,
                    SettleSubsidyStateDescription = subsidyOrder.SettlementSubsidy.Message ?? "",
                    SubsidyId = subsidyOrder.ID,
                    UpdateTime = subsidyOrder.UpdateTime.ToString("yyyy-MM-dd HH:mm:ss"),
                    CreateTime = subsidyOrder.CreateTime.ToString("yyyy-MM-dd HH:mm:ss"),
                    SubsidyOrderNo = subsidyOrder.SubsidyOrderNo ?? "",
                    IsRetried = subsidyOrder.IsRetried,
                    AdditionalContent = isNotSupportRetrySubsidy ? "（订单已取消）" : "",
                    IsSupportRetrySubsidy = !isNotSupportRetrySubsidy,
                    SharingChannel= payOrder.SharingChannel,
                });
            }
            result.Data.OrderList.TotalCount = pager.TotalCount;
            return Json(result);
        }

        /// <summary>
        /// 获取补差统计金额
        /// </summary>
        /// <param name="reqeust"></param>
        /// <returns></returns>
        public async Task<JsonResult> GetSubsidyStatisticsAmountMoney(SubsidyStatisticsAmountRequest reqeust)
        {
            ResponseModelOld<SubsidyStatisticsAmountModel> result = new ResponseModelOld<SubsidyStatisticsAmountModel>()
            {
                Code = 1,
                Data = new SubsidyStatisticsAmountModel()
                {
                    Amount = 0
                }
            };
            SubsidyOrder condition = new SubsidyOrder()
            {
                ID = reqeust.SubsidyId,
                SubsidyOrderNo = reqeust.SubsidyOrderNo,
                PayOrderId = reqeust.PayOrderId,
                SubMchId = reqeust.MchId,
                MallId = reqeust.MallId
            };
            var subsidySuccessAmount = await subsidyService.GettSubsidyStatisticsAmount(condition, reqeust.Status, reqeust.StartCreateTime, reqeust.EndCreateTime);
            result.Data.Amount = subsidySuccessAmount;
            return Json(result);
        }





        /// <summary>
        /// 重试补差
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> RetrySubsidy(RetrySubsidyRequest request)
        {
            ResponseModelOld responseModel = new ResponseModelOld()
            {
                Code = 1,
                Message = "成功"
            };

            //判断商场权限
            if (Identity.CMSUser.IdentityType != CMSUserType.InnerUser && !Identity.CMSUser.MallIDList.Contains(request.MallId))
            {
                return Json(new { success = false, mess = "没有此权限" });
            }
            var result = await subsidyService.RetrySubsidy(request.SubsidyOrderId, request.MallId);
            if (!result)
            {
                responseModel.Code = -1;//暂时写-1，后面加入mp后台的错误码
                responseModel.Message = "重试补差失败";
            }
            return Json(responseModel);

        }

        /// <summary>
        /// 获取资金池的金额
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<JsonResult> GetCashPoolMoney(CashPoolMoneyRequest request)
        {
            ResponseModelOld<List<CashPoolMoneyModel>> result = new ResponseModelOld<List<CashPoolMoneyModel>>()
            {
                Code = -1,
                Data = new List<CashPoolMoneyModel>()
            };
            var platformAccounts = await platformAccountService.GetPlatformAccountsByMallId(request.MallId);

            foreach (var platformAccount in platformAccounts)
            {
                if (platformAccount != null && !string.IsNullOrEmpty(platformAccount.Account))
                {
                    var poolRequest = new Settlement.Service.ContractModel.CashPoolMoneyRequest()
                    {
                        MallID = MallID,
                        CashPlatformID = 1,//默认微信资金池
                        ISPNO = platformAccount.Account//取出当前商户号
                    };
                    var response = await Mc.Settlement.Service.Client.APIClient.GetInstance.GetCashPoolMoneyAsync(poolRequest);

                    if (response != null && response.Code == 1)
                    {
                        CashPoolMoneyModel model = new CashPoolMoneyModel();
                        model.AvailableMoney = response.Data.AvailableMoney;
                        model.OccupyMoney = response.Data.OccupyMoney;
                        model.UseMoney = response.Data.UseMoney;
                        model.LockMoney = response.Data.LockMoney;
                        model.UseLockMoney = response.Data.UseLockMoney;
                        result.Code = 1;
                        model.Type = platformAccount.BusinessType.HasValue && platformAccount.BusinessType == ApplyCategories.WxBusinessCircle ? ApplyCategories.WxBusinessCircle : ApplyCategories.WxBusiness;
                        model.TypeDesc = model.Type.Description();
                        result.Data.Add(model);
                    }
                }
            }
            return Json(result);
        }


        /// <summary>
        /// 支付单下载
        /// </summary>
        /// <param name="searchModel">支付单实体</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> SubsidyOrdersExport(SearchSubsidyOrderModel searchModel)
        {
            if (Identity.CMSUser != null && Identity.CMSUser.ID > 0 && searchModel.MallId > 0)
            {
                //判断商场权限
                if (Identity.CMSUser.IdentityType != CMSUserType.InnerUser && !Identity.CMSUser.MallIDList.Contains(searchModel.MallId))
                {
                    return Json(new { success = false, mess = "没有此权限" });
                }

                var minute = WebConfig.Search_Minute;
                if (IsInt(minute))
                {
                    var _minute = Convert.ToInt32(minute);
                    var isExists = await exportTaskSer.IsExists(mallid: searchModel.MallId, uid: Identity.CMSUser.ID, exportType: ExportTaskType.SubsidyOrderList, minute: _minute, FilterExp: JsonConvert.SerializeObject(searchModel));
                    if (isExists)
                    {
                        return Json(new { success = true, mess = _minute + "分钟内已下载过" });
                    }
                    else
                    {
                        ExportTask exportTask = new ExportTask();
                        exportTask.ExportTaskType = ExportTaskType.SubsidyOrderList;
                        exportTask.FilterExp = JsonConvert.SerializeObject(searchModel);
                        exportTask.MallID = searchModel.MallId;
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