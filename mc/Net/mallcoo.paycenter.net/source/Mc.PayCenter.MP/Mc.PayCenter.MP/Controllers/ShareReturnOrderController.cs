using Mc.Mall.Code;
using Mc.MPUserIdentity.Enum;
using Mc.PayCenter.Entity;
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
    /// 分账回退订单
    /// </summary>
    [CheckPermission(PayCenterPermissionList.OrdersExport)]
    public class ShareReturnOrderController : BaseController
    {

        private SharingProfitService sharingProfitService = new SharingProfitService();
        private PayChannelService payChannelService = new PayChannelService();


        /// <summary>
        /// 任务
        /// </summary>
        private ExportTaskService exportTaskSer = new ExportTaskService();

        /// <summary>
        /// 回退列表
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public ActionResult List(long mallId)
        {
            return View();
        }

        /// <summary>
        /// 获取分账回退订单数据
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> GetReturnOrderList(ShareReturnOrderListRequest searchModel, int pageIndex = 1, int pageSize = 10)
        {
            var channelInfoList = await payChannelService.GetAllChannelInfos();
            ResponseModelOld<ShareReturnOrderListModel> result = new ResponseModelOld<ShareReturnOrderListModel>()
            {
                Code = 1,
                Data = new ShareReturnOrderListModel()
                {
                    OrderList = new Pager<ShareReturnOrderEntity>
                    {
                        Data = new List<ShareReturnOrderEntity>(),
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

            SharingProfitReturnOrder condition = new SharingProfitReturnOrder()
            {
                ID = searchModel.ShareReturnId,
                TransactionId = searchModel.TransactionId,
                PayOrderId = searchModel.PayOrderId,
                ReturnMchNo = searchModel.ReturnMchNo,
                MallId = searchModel.MallId,
                ReturnMerchantName = searchModel.ReturnMchName,
                PayRefundOrderId = searchModel.RefundOrderId,
                ShareOrderId = searchModel.ShareOrderId,
                ReturnStatus = searchModel.Status,
                Channel = searchModel.Channel,
                ReturnType = searchModel.ShareReturnType,
                AccountType = searchModel.AccountType
            };

            Pager<SharingProfitReturnOrder> pager = await sharingProfitService.GetShareReturnOrderList(condition, pageIndex, pageSize);
            foreach (var returnOrder in pager.Data)
            {
                result.Data.OrderList.Data.Add(new ShareReturnOrderEntity()
                {
                    ReturnAmount = Convert.ToDecimal(returnOrder.ReturnAmount * 0.01),
                    ShareOrderId = returnOrder.ShareOrderId,
                    ShareReturnId = returnOrder.ID,
                    ChannelDesc = channelInfoList.First(l => l.EnumValue == returnOrder.Channel)?.DetailName,
                    RefundOrderId = string.IsNullOrEmpty(returnOrder.PayRefundOrderId) ? "--" : returnOrder.PayRefundOrderId,
                    MallId = returnOrder.MallId,
                    TransactionId = returnOrder.TransactionId,
                    PayOrderId = returnOrder.PayOrderId,
                    AccountTypeDesc = returnOrder.AccountType == MerchantAccountType.Shop ? returnOrder.ReturnMerchantName : returnOrder.AccountType.Description(),
                    ReturnMchNo = returnOrder.ReturnMchNo,
                    ReturnTypeDesc = returnOrder.ReturnType.Description(),
                    ShareReturnStatus = (int)returnOrder.ReturnStatus,
                    ReturnStatusDesc = returnOrder.ReturnStatus.Description(),
                    FinishTime = returnOrder.FinishTime == DateTime.MinValue ? "--" : returnOrder.FinishTime.ToString("yyyy-MM-dd HH:mm:ss"),
                    ErrMsg = returnOrder.ReturnStatus == ShareProfitReturnStatus.RefturnFailed ? returnOrder.ErrMsg : ""
                    ,
                    IsShowErr = returnOrder.ReturnStatus == ShareProfitReturnStatus.RefturnFailed ? true : false

                }); ;
            }
            result.Data.OrderList.TotalCount = pager.TotalCount;
            return Json(result);
        }

        /// <summary>
        /// 分账回退单下载
        /// </summary>
        /// <param name="searchModel">支付单实体</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> ReturnOrdersExport(Mc.PayCenter.Entity.Models.SearchShareReturnModel searchModel)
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
                    var isExists = await exportTaskSer.IsExists(mallid: searchModel.MallId, uid: Identity.CMSUser.ID, exportType: ExportTaskType.SharingReturnOrderList, minute: _minute, FilterExp: JsonConvert.SerializeObject(searchModel));
                    if (isExists)
                    {
                        return Json(new { success = true, mess = _minute + "分钟内已下载过" });
                    }
                    else
                    {
                        ExportTask exportTask = new ExportTask();
                        exportTask.ExportTaskType = ExportTaskType.SharingReturnOrderList;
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