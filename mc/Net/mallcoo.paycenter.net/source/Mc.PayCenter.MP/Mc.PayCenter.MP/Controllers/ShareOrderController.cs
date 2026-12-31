using Mc.Mall.Code;
using Mc.MPUserIdentity.Enum;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.PayChannels;
using Mc.PayCenter.Enum;
using Mc.PayCenter.MP.Filters;
using Mc.PayCenter.MP.Models;
using Mc.PayCenter.MP.Util;
using Mc.PayCenter.Service;
using Mc.PayCenter.Util;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Mc.PayCenter.MP.Controllers
{
    /// <summary>
    /// 分账单表
    /// </summary>
    [CheckPermission(PayCenterPermissionList.OrdersExport)]
    public class ShareOrderController : BaseController
    {

        private SharingProfitService sharingProfitService = new SharingProfitService();
        private PayChannelService payChannelService = new PayChannelService();

        /// <summary>
        /// 任务
        /// </summary>
        private ExportTaskService exportTaskSer = new ExportTaskService();

        // GET: ShareOrder
        /// <summary>
        /// 分账单列表
        /// </summary>
        /// <param name="mallid"></param>
        /// <returns></returns>
        public ActionResult List(long mallId, string shareOrderId = "", string payOrderId = "")
        {
            ViewBag.PayOrderId = payOrderId;
            ViewBag.ShareOrderId = shareOrderId;
            return View();
        }

        /// <summary>
        /// 获取分账订单数据
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> GetOrderList(ShareOrderListRequest searchModel, int pageIndex = 1, int pageSize = 10)
        {
            List<PayChannelInfo> payChannelInfoList = await payChannelService.GetAllChannelInfos();
            ResponseModelOld<ShareOrderListModel> result = new ResponseModelOld<ShareOrderListModel>()
            {
                Code = 1,
                Data = new ShareOrderListModel()
                {
                    OrderList = new Pager<ShareOrderEntity>
                    {
                        Data = new List<ShareOrderEntity>(),
                        PageIndex = pageIndex,
                        PageSize = pageSize,
                        TotalCount = 0
                    }
                }
            };

            //判断商场权限
            if (Identity.CMSUser.IdentityType != CMSUserType.InnerUser && !Identity.CMSUser.MallIDList.Contains(searchModel.MallId))
            {
                result.Code = ResponseCode.NotHasAuthorization.GetValue();
                result.Message = ResponseCode.NotHasAuthorization.Description();
                return Json(result);
            }

            SharingProfitOrder condition = new SharingProfitOrder()
            {
                MallId = searchModel.MallId,
                ID = searchModel.ShareOrderId,
                ChannelOrderId = searchModel.ChannelShareOrderId,
                PayOrderId = searchModel.PayOrderId,
                TransactionId = searchModel.TransactionId,
                MchNo = searchModel.MchNo,
                MerchantName = searchModel.MchName,
                ShareStatus = searchModel.Status,
                Channel = searchModel.Channel == (int)PayChannel.AllInSharing ? (int)PayChannel.None : searchModel.Channel,
                SharingChannel = searchModel.Channel == (int)PayChannel.AllInSharing ? PayChannel.AllInSharing : PayChannel.None,
                AccountType = searchModel.AccountType,
                ShareType = searchModel.ShareType,
                ShareOrderNo = searchModel.ShareOrderNo,
                ShareFlowId = searchModel.ShareFlowId,
            };
            Pager<SharingProfitOrder> pager = await sharingProfitService.GetShareOrderList(condition, pageIndex, pageSize);
            foreach (var shareOrder in pager.Data)
            {

                var shareEntity = new ShareOrderEntity()
                {
                    Amount = Convert.ToDecimal(shareOrder.Amount * 0.01),
                    RefundableAmonut = Convert.ToDecimal(shareOrder.RefundableAmonut * 0.01),
                    ShareOrderId = shareOrder.ID,
                    ChannelShareOrderId = shareOrder.ChannelOrderId ?? "",
                    ChannelDesc = payChannelInfoList.FirstOrDefault(l => l.EnumValue == shareOrder.Channel)?.DetailName,
                    MallId = shareOrder.MallId,
                    TransactionId = shareOrder.TransactionId,
                    PayOrderId = shareOrder.PayOrderId,
                    AccountTypeDesc = shareOrder.AccountType == MerchantAccountType.Shop ? shareOrder.MerchantName : shareOrder.AccountType.Description(),
                    MchNo = shareOrder.MchNo,
                    ShareTypeDesc = shareOrder.ShareType.Description(),
                    ShareStatus = (int)shareOrder.ShareStatus,
                    ShareStatusDesc = shareOrder.ShareStatus.Description(),
                    FinishTime = shareOrder.FinishTime == DateTime.MinValue ? "--" : shareOrder.FinishTime.ToString("yyyy-MM-dd HH:mm:ss"),
                    DetailId = string.IsNullOrEmpty(shareOrder.DetailId) ? "" : shareOrder.DetailId,
                    ShareOrderNo = shareOrder.ShareOrderNo ?? "",
                    ShareSuccessFlowId = shareOrder.ShareStatus == SharingProfitStatus.Finished && !string.IsNullOrEmpty(shareOrder.ShareFlowId) ?
                    shareOrder.ShareFlowId : "",
                    IsCanRetry = shareOrder.ShareStatus == SharingProfitStatus.Failed && shareOrder.IsCanRetry,
                };

                if (shareOrder.SharingChannel == PayChannel.AllInSharing)
                {
                    shareEntity.ChannelDesc += "（通联）";
                }
                if (shareOrder.ShareStatus == SharingProfitStatus.Failed || shareOrder.ShareStatus == SharingProfitStatus.AutoRetry)
                {
                    shareEntity.IsShowErr = true;
                    shareEntity.ErrMsg = shareOrder.ErrMsg;
                }
                else
                {
                    shareEntity.IsShowErr = false;
                    shareEntity.ErrMsg = "";
                }
                result.Data.OrderList.Data.Add(shareEntity);
            }
            result.Data.OrderList.TotalCount = pager.TotalCount;
            return Json(result);
        }


        /// <summary>
        /// 分账单下载
        /// </summary>
        /// <param name="searchModel">支付单实体</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> ShareOrdersExport(Mc.PayCenter.Entity.Models.SearchShareOrderModel searchModel)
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
                    var isExists = await exportTaskSer.IsExists(mallid: searchModel.MallId, uid: Identity.CMSUser.ID, exportType: ExportTaskType.SharingOrderList, minute: _minute, FilterExp: JsonConvert.SerializeObject(searchModel));
                    if (isExists)
                    {
                        return Json(new { success = true, mess = _minute + "分钟内已下载过" });
                    }
                    else
                    {
                        ExportTask exportTask = new ExportTask();
                        exportTask.ExportTaskType = ExportTaskType.SharingOrderList;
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


        /// <summary>
        /// 手动重试分账
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> ManualRetryShare(RetryShareRequest request)
        {
            ResponseModelOld responseModel = new ResponseModelOld()
            {
                Code = 1,
                Message = "成功"
            };
            var resultCode = await sharingProfitService.ManualRetryShare(request.ShareOrderId, request.MallId);
            if (resultCode != ResponseCode.Success)
            {
                responseModel.Code = (int)resultCode;
                responseModel.Message = "重试分账失败:" + resultCode.Description();
            }
            return Json(responseModel);
        }
    }
}