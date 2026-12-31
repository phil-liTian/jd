using Mc.Mall.Code;
using Mc.Park.Service;
using Mc.Park.Service.ContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;
using Mc.PayCenter.Protocol;
using Mc.Mall.Enum;
using Microsoft.AspNetCore.Mvc;
using Mc.Park.Service.WebApi.Filter;
using Mc.PayCenter.Protocol.Std;

namespace Mc.Park.Service.WebApi.Controllers
{
    public class ParkFeeController : BaseApiController
    {
        /// <summary>
        /// 获取停车费
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken(IsThrowException= false)]
        public async Task<GetParkFeeResponse> GetParkFee(GetParkFeeRequest request)
        {
            GetParkFeeResponse result = new GetParkFeeResponse();

            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await parkFeeService.GetParkFee(request.MallID, request.ParkID, UID, request.OpenId, request.PlateNo, FormatTicket(request.Barcode), "", request.CouponID, request.IsUseBonus, request.ChooseBonus, request.IsUseMallAllowance, request.IsUseVipRights);
            return result;
        }

        /// <summary>
        /// 支付停车费
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetParkOrderResponse> PayParkFee(GetParkOrderRequest request)
        {
            GetParkOrderResponse result = new GetParkOrderResponse();

            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await parkFeeService.PayParkFee(request.MallID, request.ParkID, request.UID, request.OpenId, request.PlateNo, FormatTicket(request.Barcode), "", request.CouponID, request.IsUseBonus, request.ChooseBonus, request.IsUseMallAllowance, request.IsUseVipRights,request.IsUseOtherRights,(Enum.PayType)request.PayType, orderID: request.OrderID);
            return result;
        }

        /// <summary>
        /// 停车费回调
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetPayParkFeeResponse> PayParkFeeNotify(GetPayParkFeeRequest request)
        {
            GetPayParkFeeResponse result = new GetPayParkFeeResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await parkFeeService.PayParkFeeNotify(request.OrderTradeNo, request.OrderPrice, request.PaymentPlatformTradeNo, DateTime.Now, (Enum.PayType)request.PayType);
            return result;
        }

        /// <summary>
        /// 支付中心支付成功回调
        /// </summary>
        /// <param name="notify"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken(IsThrowException=false)]
        public async Task<Raven.Rpc.IContractModel.ResponseModel<int>> PayParkFeeNotifyByPayCenter(AppPayNotify notify)
        {
            Raven.Rpc.IContractModel.ResponseModel<int> result = new Raven.Rpc.IContractModel.ResponseModel<int>() { Code = 1 };
            if (notify == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await parkFeeService.PayParkFeeNotifyV2(notify.OrderNo, (double)(notify.Amount * (decimal)100.0), notify.TransactionId, notify.PaymentTime,
                (Enum.PayType)notify.PayChannel, user_id: notify.Buyer, payOrderId: notify.PayOrderId, AppId: notify.AppId);

            result.Code = 1;
            return result;
        }

        /// <summary>
        /// 支付中心退款回调
        /// </summary>
        [HttpPost]
        [CheckUserToken(IsThrowException=false)]
        public async Task<Raven.Rpc.IContractModel.ResponseModel<int>> RefundCallBackByPayCenter(AppRefundNotify notify)
        {
            Raven.Rpc.IContractModel.ResponseModel<int> result = new Raven.Rpc.IContractModel.ResponseModel<int>() { Code = 1 };
            if (notify == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await parkFeeService.RefundCallBackByPayCenter(notify);

            result.Code = 1;
            return result;
        }

        /// <summary>
        /// 生成线下停车费订单
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken(IsThrowException=false)]
        public async Task<SetParkFeeResponse> SetParkFee(SetParkFeeRequest request)
        {
            SetParkFeeResponse result = new SetParkFeeResponse();

            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await parkFeeService.SetParkFee(request.MallID, request.ParkID, UID, request.OpenId, request.PlateNo, request.Barcode, request.FeeID, request.EntryTime, request.ParkingMinutes, request.OrderPrice, (Enum.PayType)request.PayType, request.Extensions);
            return result;
        }

        [HttpPost]
        [CheckUserToken(IsThrowException=false)]
        public async Task<OrderTradeNoResponse> HandlePayOrderSync(OrderTradeNoRequest request)
        {
            OrderTradeNoResponse result = new OrderTradeNoResponse();

            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await parkFeeService.HandlePayOrder(request.OrderTradeNo);
            return result;
        }

        /// <summary>
        /// 获取停车费 (服务台)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetParkFeeResponse> GetParkFeeBackStage(GetParkFeeRequest request)
        {
            GetParkFeeResponse result = new GetParkFeeResponse();

            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await parkFeeService.GetParkFeeBackStage(request.MallID, request.ParkID, request.PlateNo, FormatTicket(request.Barcode), request.CardNo, request.Mobile);
            return result;
        }

        /// <summary>
        /// 支付停车费 (服务台)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetParkOrderResponse> PayParkFeeBackStage(GetParkOrderRequest request)
        {
            GetParkOrderResponse result = new GetParkOrderResponse();

            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await parkFeeService.PayParkFeeBackStage(request.MallID, request.ParkID, request.PlateNo, FormatTicket(request.Barcode), request.CardNo, request.Mobile, (Enum.PayType)request.PayType, orderID: request.OrderID);
            return result;
        }

        /// <summary>
        /// 车场订单同步到支付宝
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>       
        [HttpPost]
        public async Task<ParkFeeOrderSyncResponse> ParkFeeOrderSync(ParkFeeOrderSyncRequest request)
        {
            ParkFeeOrderSyncResponse result = new ParkFeeOrderSyncResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await parkFeeService.ParkFeeOrderSync(request.OrderNo,request.UserID,request.PayOrderID,request.PaymentPlatformTradeNo,request.PayTime);
            return result;
        }

        /// <summary>
        /// 通过商场ID和车牌号进行费用查询
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken(IsThrowException=false)]
        [GetTraceID]
        public async Task<GetParkFeeResponse> GetParkFeeV2(GetParkFeeRequest request)
        {
            GetParkFeeResponse result = new GetParkFeeResponse();

            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await parkFeeService.GetParkFeeV2(request.MallID, request.PlateNo, request.Barcode);
            return result;
        }

        /// <summary>
        /// 订单任务
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<Raven.Rpc.IContractModel.ResponseModel<int>> OrderNodeTask()
        {
            Raven.Rpc.IContractModel.ResponseModel<int> result = new Raven.Rpc.IContractModel.ResponseModel<int>();
            await orderNodeTaskService.OrderNodeTask();
            result.Code = 1;
            return result;
        }

        /// <summary>
        /// 订单任务表清理
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<Raven.Rpc.IContractModel.ResponseModel<int>> OrderNodeTaskClear()
        {
            Raven.Rpc.IContractModel.ResponseModel<int> result = new Raven.Rpc.IContractModel.ResponseModel<int>();
            await orderNodeTaskService.OrderNodeTaskClear();
            result.Code = 1;
            return result;
        }

        /// <summary>
        /// 获取车场登录Token
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetThirdParkModelResponse> GetLoginForToken(GetParkFeeRequest request)
        {
            GetThirdParkModelResponse result = new GetThirdParkModelResponse();
            var res = await parkFeeService.GetLoginForToken(request.MallID);
            result.Code = res.resultCode == 0 ? 1 : res.resultCode;
            if (result.Code == 1)
            {
                result.Data = new ThirdParkModel()
                {
                    Token = res.token
                };
            }
            return result;
        }

        /// <summary>
        /// 通过用户UID、车牌号进行费用查询
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken(false)]
        [GetTraceID]
        public async Task<GetParkFeeResponse> GetParkFeeInfo(GetParkFeeRequest request)
        {
            GetParkFeeResponse result = new GetParkFeeResponse();

            if (request == null || (request.UID == 0 && string.IsNullOrWhiteSpace(request.PlateNo)))
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await parkFeeService.GetParkFeeInfo(request.MallID, request.UID, request.PlateNo, request.Barcode);
            return result;
        }

        /// <summary>
        /// 获取常用车牌列表V2，删除了2.0版本中默认填上的车牌，因为默认车牌要查用户中心的接口，有可能会卡,而且还会获取广告，所以重新写个新的 add by wulefu 2018-12-19
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<CommonPlateListResponse> GetCommonPlateListV2(CommonPlateListRequest request)
        {
            CommonPlateListResponse result = new CommonPlateListResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await parkUserService.GetCommonPlateListForA(request.MallID, request.ParkID, request.UID, request.OpenId, request.UUID, request.CarInputType);
            return result;
        }
    }
}
