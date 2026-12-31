using Mc.ClientUser.Enum;
using Mc.Custom.ClientApp.API.HostCore.Filter;
using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.Lease;
using Mc.PayCenter.Protocol;
using Newtonsoft.Json;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostCore.Controllers
{
    /// <summary>
    /// 物品租借
    /// </summary>
    public class LeaseController : BaseApiController
    {
        /// <summary>
        /// 获取租借配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<LeaseConfigResponse> LeaseConfig(LeaseConfigRequest request)
        {
            return await LeaseService.GetLeaseConfig(request);
        }

        /// <summary>
        /// 租借物品信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<LeaseItemsResponse> LeaseItems(LeaseItemsRequest request)
        {
            return await LeaseService.GetLeaseItems(request, UID);
        }

        /// <summary>
        /// 租借物品信息（内部服务调用，无需用户Token校验，UID由入参传入）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<LeaseItemsResponse> LeaseItemsByUID(LeaseItemsByUIDRequest request)
        {
            return await LeaseService.GetLeaseItemsByUID(request, request.UID);
        }

        /// <summary>
        /// 后端 获取租借物品信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<LeaseTotalItemsResponse> LeaseItemList(LeaseItemsRequest request)
        {
            return await LeaseService.GetLeaseItemList(request);
        }

        /// <summary>
        /// 预约租借
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<BookLeaseModel>> BookLease(BookLeaseRequest request)
        {
            return await LeaseService.BookLease(request, UID);
        }
        /// <summary>
        /// 归还
        /// </summary>
        /// <param name="request"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public  async Task<ResponseModel<BookLeaseModel>> PayUseFee(PayUseFeeRequest request)
        {
            return await LeaseService.PayUseFee(request, UID);
        }
        /// <summary>
        /// C端扫描猫管家二维码后，获取使用时间，超时，积分兑换
        /// 使用费支付页面
        /// </summary>
        /// <param name="request"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public  async Task<PayLeaseItemInfoResponse> GetPayLeaseItemInfo(GetPayLeaseInfoRequest request)
        {
            return await LeaseService.GetPayLeaseItemInfo(request, UID);
        }

        /// <summary>
        /// 支付中心支付成功回调
        /// </summary>
        /// <param name="notify"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Raven.Rpc.IContractModel.ResponseModel<int>> PayBookOrderNotifyByPayCenter(AppPayNotify notify)
        {
            Raven.Rpc.IContractModel.ResponseModel<int> result = new Raven.Rpc.IContractModel.ResponseModel<int>() { Code = 1 };
            if (notify == null)
            {
                result.Code = 0;
                result.Message = "参数异常";
                return result;
            }
            return await LeaseService.PayBookOrderNotify(notify);
        }

        /// <summary>
        /// 租借使用费支付中心支付成功回调
        /// </summary>
        /// <param name="notify"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Raven.Rpc.IContractModel.ResponseModel<int>> PayUseFeeNotifyByPayCenter(AppPayNotify notify)
        {
            Raven.Rpc.IContractModel.ResponseModel<int> result = new Raven.Rpc.IContractModel.ResponseModel<int>() { Code = 1 };
            if (notify == null)
            {
                result.Code = 0;
                result.Message = "参数异常";
                return result;
            }
            return await LeaseService.PayUseFeeNotify(notify);
        }

        /// <summary>
        /// 获取租借列表页的配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<LeaseItemsConfigResponse> LeaseItemsConfig(LeaseItemsConfigRequest request)
        {
            return await LeaseService.GetLeaseItemsConfig(request, UID);
        }
        /// <summary>
        /// 订单信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<LeaseOrdersResponse> LeaseOrders(LeaseOrdersRequest request)
        {
            return await LeaseService.GetLeaseOrders(request, UID);
        }
        /// <summary>
        /// 订单信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<LeaseResultModel>> LeaseResult(LeaseResultRequest request)
        {
            if(request.OrderNo.Substring(0,3)=="ZJU")
                return  await LeaseService.GetZJULeaseResult(request, UID);
            return await LeaseService.GetLeaseResult(request, UID);
        }
        /// <summary>
        /// 取消订单
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<LeaseOrdersModel>> cancelOrder(cancelOrderRequest request)
        {
            return await LeaseService.cancelOrder(request, UID);
        }
        /// <summary>
        /// 取消使用费支付单
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<LeaseOrdersModel>> CancelUFOrder(cancelOrderRequest request)
        {
            return await LeaseService.CancelUFOrder(request, UID);
        }
        /// <summary>
        /// 支付中心退款成功回调
        /// </summary>
        /// <param name="notify"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Raven.Rpc.IContractModel.ResponseModel<int>> RefundCallBackNotifyByPayCenter(AppRefundNotify notify)
        {
            Raven.Rpc.IContractModel.ResponseModel<int> result = new Raven.Rpc.IContractModel.ResponseModel<int>() { Code = 1 };
            if (notify == null)
            {
                result.Code = 0;
                result.Message = "参数异常";
                return result;
            }
            return await LeaseService.RefundCallBackNotify(notify);
        }

        /// <summary>
        /// 库存提醒定时任务
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> ReminderJob(BaseRequest request)
        {
            await LeaseService.ReminderJob();
            return new ResponseModel();
        }

        /// <summary>
        /// 订单管理定时任务
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> OrderManagerJob(BaseRequest request)
        {
            await LeaseService.OrderManagerJob();
            return new ResponseModel();
        }

        /// <summary>
        /// 订单通知周期任务
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> OrderReminderJob(BaseRequest request)
        {
            await LeaseService.OrderReminderJob();
            return new ResponseModel();
        }
        #region 2.0 新版本6.4
        /// <summary>
        /// 获取物品详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<LeaseItemResponse> GetLeaseItemInfoWithLimit(LeaseItemRequest request)
        {
            return await LeaseService.GetLeaseItemInfo(request, UID, true);
        }

        /// <summary>
        /// 获取物品详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<LeaseItemResponse> GetLeaseItemInfo(LeaseItemRequest request)
        {
            return await LeaseService.GetLeaseItemInfo(request, UID, false);
        }


        /// <summary>
        /// 获取订单状态
        /// 轮询查询
        /// 20230831增加已归还待支付
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<LeaseStatusModel>> GetLeaseOrderStatus(LeaseResultRequest request)
        {
            return await LeaseService.GetLeaseOrderStatus(request, UID);
        }


        #endregion

        #region 租借数据-bookcount表，LID=0
        [HttpPost]
        public async Task<LeaseConfigResponse> UpdateBookStatisticsLID(cancelOrderRequest request)
        {
            return await LeaseService.UpdateBookStatisticsLID(request);
        }
        #endregion

        #region test 
        //[HttpPost]
        //public async Task<LeaseConfigResponse> UpdateTestOrderByOrderNo(cancelOrderRequest request)
        //{
        //    return await LeaseService.UpdateTestOrderByOrderNo(request);
        //}
        #endregion


        #region 刷 UserID 数据
        /// <summary>
        /// 获取物品详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<bool> UpdateLeaseItemOrderInfo(UpdateOrderRequest request)
        {
            return await LeaseService.UpdateLeaseItemOrderInfo(request);
        }

        #endregion


    }
}
