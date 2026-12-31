using Mc.Custom.ClientApp.API.HostCore.Filter;
using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.Parking;
using Mc.PayCenter.Protocol;
using System;
using System.Threading.Tasks;
using System.Web.Http;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace Mc.Custom.ClientApp.API.HostCore.Controllers
{
    public class ParkingController : BaseApiController
    {
        Lazy<ParkingService> ParkingService = new Lazy<ParkingService>();
        Lazy<ParkingReservationService> ParkingReservationService = new Lazy<ParkingReservationService>();
        /// <summary>
        /// 车场接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> ParkingReservationEnterExitNotify(EnterExitNotify request)
        {
            return await ParkingReservationService.Value.ParkingReservationEnterExitNotify(request);
        }

        /// <summary>
        /// 预约订单逾期通知接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> ParkingReservationNotEnterOrderNotify(ParkingReservationNotEnterOrderNotifyRequest request)
        {
            return await ParkingReservationService.Value.ParkingReservationNotEnterOrderNotify(request);
        }

        /// <summary>
        /// 车场预约区域信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ParkingReservationAreaInfoResponse> ParkingReservationAreaInfo(ParkingReservationAreaInfoRequest request)
        {
            request.UID = UID;
            return await ParkingReservationService.Value.ParkingReservationAreaInfo(request);
        }

        ///// <summary>
        ///// 车场预约区域信息 - 第三方
        ///// </summary>
        ///// <param name="request"></param>
        ///// <returns></returns>
        //[HttpPost]
        //[CheckUserToken]
        //public async Task<ParkingReservationAreaInfoResponse> ParkingReservationTrdAreaInfo(ParkingReservationAreaInfoRequest request)
        //{
        //    request.UID = UID;
        //    return await ParkingService.Value.ParkingReservationTrdAreaInfo(request);
        //}

        /// <summary>
        /// 预约订单列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ParkingReservationOrderListResponse> ParkingReservationOrderList(ParkingReservationOrderListRequest request)
        {
            request.UID = UID;
            return await ParkingReservationService.Value.ParkingReservationOrderList(request);
        }

        /// <summary>
        /// 预约信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ParkingReservationOrderDetailResponse> ParkingReservationOrderDetail(ParkingReservationOrderDetailRequest request)
        {
            request.UID = UID;
            return await ParkingReservationService.Value.ParkingReservationOrderDetail(request);
        }

        /// <summary>
        /// 预约延长支付信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ParkingReservationOrderDetailResponse> ParkingReservationRenewInfo(ParkingReservationOrderDetailRequest request)
        {
            request.UID = UID;
            return await ParkingReservationService.Value.ParkingReservationRenewInfo(request);
        }

        /// <summary>
        /// 预约
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ParkingReservationCreateOrderResponse> ParkingReservationCreateOrder(ParkingReservationCreateOrderRequest request)
        {
            request.UID = UID;
            return await ParkingReservationService.Value.ParkingReservationCreateOrder(request);
        }

        /// <summary>
        /// 取消预约
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ParkingReservationCancelResponse> ParkingReservationCancel(ParkingReservationCancelRequest request)
        {
            request.UID = UID;
            return await ParkingReservationService.Value.ParkingReservationCancel(request);
        }
        /// <summary>
        /// 延长预约
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ParkingReservationRenewResponse> ParkingReservationRenewOrder(ParkingReservationRenewRequest request)
        {
            request.UID = UID;
            return await ParkingReservationService.Value.ParkingReservationRenewOrder(request);
        }

        /// <summary>
        /// 取消延长
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ParkingReservationRenewResponse> ParkingReservationCancelRenew(ParkingReservationRenewRequest request)
        {
            request.UID = UID;
            return await ParkingReservationService.Value.ParkingReservationCancelRenew(request);
        }

        /// <summary>
        /// 支付回调
        /// </summary>
        /// <returns></returns>
        public async Task<Raven.Rpc.IContractModel.ResponseModel<int>> ReservationOrderNotifyByPayCenter(AppPayNotify notify)
        {
            Raven.Rpc.IContractModel.ResponseModel<int> result = new Raven.Rpc.IContractModel.ResponseModel<int>() { Code = 1 };
            if (notify == null)
            {
                result.Code = 0;
                result.Message = "参数异常";
                return result;
            }
            return await ParkingReservationService.Value.PayBookOrderNotify(notify);
        }

        /// <summary>
        /// 退款回调
        /// </summary>
        /// <returns></returns>
        public async Task<Raven.Rpc.IContractModel.ResponseModel<int>> ReservationRefundNotifyByPayCenter(AppRefundNotify notify)
        {
            Raven.Rpc.IContractModel.ResponseModel<int> result = new Raven.Rpc.IContractModel.ResponseModel<int>() { Code = 1 };
            if (notify == null)
            {
                result.Code = 0;
                result.Message = "参数异常";
                return result;
            }

            return await ParkingReservationService.Value.RefundCallBackNotify(notify);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<long>> GetParkID(Park.Service.ContractModel.GetParkIDRequest request)
        {
            return await ParkingService.Value.getParkID(request);
        }

        /// <summary>
        /// 车位预约通知接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> ParkingReservationOrderNotify(ParkingReservationOrderNotifyRequest request)
        {
            var notifyRes = await ParkingReservationService.Value.NotifyParking(request.MallID, request.OrderNo, request.NotifyType, isNeedUpdateOrder: true);
            return new ResponseModel() { Code = notifyRes.Success ? 1 : 0, Message = notifyRes.Message };
        }

        /// <summary>
        /// 车位预约 - 订单定时任务
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public ResponseModel ParkingReservationOrderJob()
        {
            var _ = Task.Run(async () =>
            {
                await ParkingReservationService.Value.OrderJob();
            });
            return new ResponseModel() { Code = 1 };
        }

        /// <summary>
        /// 车位预约 - 推送订单信息到BI
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> ParkingReservationSendOrderToBIAsync(ParkingReservationOrderDetailRequest request)
        {
            return await ParkingReservationService.Value.SendOrderToBIAsync(request.MallID, request.OrderNo);
        }

        /// <summary>
        /// 车位预约 - 推送历史订单信息到BI
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> ParkingReservationSendOldOrderToBIAsync(ParkingReservationSendOldOrderToBIRequest request)
        {
            if (request.MallID == 0)
            {
                return new ResponseModel() { Code = 0, Message = "参数错误" };
            }
            if (request.OrderId.HasValue)
            {
                return await ParkingReservationService.Value.SendOrderToBIAsync(request.MallID, request.OrderId.Value);
            }
            else if (request.StartTime.HasValue && request.EndTime.HasValue && (request.Status != null && request.Status.Count() > 0))
            {
                return await ParkingReservationService.Value.SendOrdersToBIAsync(request.MallID, request.StartTime.Value, request.EndTime.Value, request.Status);
            }
            else
            {
                return new ResponseModel() { Code = 0, Message = "参数错误" };
            }
        }
    }
}
