using Mallcoo.Liteapp.Intercept.Filter;
using Mc.Mall.Code;
using Mc.Mall.Enum;
using Mc.Park.ClientApp.WebApi.Filter;
using Mc.Park.ClientApp.WebApi.Util;
using Mc.Park.DiscountService.ContractModel;
using Mc.Park.Service.ContractModel;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.Protocol.Std;
using Microsoft.AspNetCore.Mvc;
using NPOI.SS.Formula.Functions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Park.ClientApp.WebApi.Controllers
{
    //[CheckUserToken]
    public class ParkFeeController : BaseApiController
    {
        /// <summary>
        /// 设置会员权益
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<MemberRightsResponse> SetUserRight(MemberRightsRequest request)
        {
            MemberRightsResponse result = new MemberRightsResponse();

            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await parkUserService.SetUserRight(request.MallID, request.UID, request.Mobile, request.CardNo, request.PromotionID, request.CouponID);
            return result;
            //return Mc.Park.Service.Client.ServiceClient.GetInstance.SetUserRightAsync(request);
        }

        /// <summary>
        /// 获取会员权益
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<MemberRightsResponse> GetUserRight(MemberRightsRequest request)
        {
            MemberRightsResponse result = new MemberRightsResponse();

            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await parkUserService.GetUserRight(request.MallID, request.UID);
            return result;
            //return Mc.Park.Service.Client.ServiceClient.GetInstance.GetUserRightAsync(request);
        }

        /// <summary>
        /// 获取停车费
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken(false)]
        public async Task<GetParkFeeResponse> GetParkFee(GetParkFeeRequest request)
        {
            GetParkFeeResponse result = new GetParkFeeResponse();

            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await parkFeeService.GetParkFee(request.MallID, request.ParkID, UID, request.OpenId, request.PlateNo, request.Barcode, "", request.CouponID, request.IsUseBonus, request.ChooseBonus, request.IsUseMallAllowance, request.IsUseVipRights, request.IsUseOtherRights, request.IsVerifyWaitPay, couponName: request.CouponName);
            return result;
            //return Mc.Park.Service.Client.ServiceClient.GetInstance.GetParkFeeAsync(request);
        }

        /// <summary>
        /// 获取停车费快照
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken(false)]
        public async Task<GetParkFeeResponse> GetParkFeeSnapShot(GetParkOrderRequest request)
        {
            GetParkFeeResponse result = new GetParkFeeResponse();

            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await parkFeeService.GetParkFeeSnapShot(request.MallID, request.ParkID, UID, request.OrderID);
            return result;
        }


        /// <summary>
        /// 生成线下停车费订单
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken(false)]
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
            //return Mc.Park.Service.Client.ServiceClient.GetInstance.SetParkFeeAsync(request);
        }

        /// <summary>
        /// 获取停车券
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken(false)]
        public async Task<GetParkCouponResponse> GetParkCoupon(GetParkCouponRequest request)
        {
            GetParkCouponResponse result = new GetParkCouponResponse();

            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await parkDeduService.GetParkCoupon(request.MallID, UID, request.ParkID);
            return result;
            //return Mc.Park.Service.Client.ServiceClient.GetInstance.GetParkCouponAsync(request);
        }

        /// <summary>
        /// 获取停车券使用状况
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken(false)]
        public async Task<GetCouponUseInfoResponse> GetCouponUseInfo(GetCouponUseInfoRequest request)
        {
            GetCouponUseInfoResponse result = new GetCouponUseInfoResponse();

            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await parkDeduService.GetCouponUseInfo(request.MallID, UID, request.ParkID);
            return result;
        }

        /// <summary>
        /// 支付停车费
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [Obsolete]
        public async Task<GetParkOrderResponse> PayParkFee(GetParkOrderRequest request)
        {
            GetParkOrderResponse result = new GetParkOrderResponse();

            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await parkFeeService.PayParkFee(request.MallID, request.ParkID, request.UID, request.OpenId, request.PlateNo, request.Barcode, "", request.CouponID, request.IsUseBonus, request.ChooseBonus, request.IsUseMallAllowance, request.IsUseVipRights, request.IsUseOtherRights, (Enum.PayType)request.PayType, orderID: request.OrderID);
            return result;
            //return Mc.Park.Service.Client.ServiceClient.GetInstance.PayParkFeeAsync(request);
        }

        /// <summary>
        /// 支付停车费
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayParkFeeResponse> PayParkFeeV2(PayParkFeeRequest request)
        {
            PayParkFeeResponse result = new PayParkFeeResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await parkFeeService.PayParkFeeV2(request.MallID, request.ParkID, request.UID, request.OpenId, request.PlateNo, request.Barcode, "", request.CouponID, request.CouponName, request.IsUseBonus, request.ChooseBonus, request.IsUseMallAllowance, request.IsUseVipRights, request.IsUseOtherRights, (Mc.Park.Enum.PayType)request.PayType, request.ReturnUrl, orderID: request.OrderID);
            return result;
        }

        #region 龙湖定制车场时增加龙湖的停车券
        /// <summary>
        /// 支付停车费
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayParkFeeResponse> PayParkFeeCustom(PayParkFeeRequest request)
        {
            PayParkFeeResponse result = new PayParkFeeResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await parkFeeService.PayParkFeeCustom(request.MallID, request.ParkID, request.UID, request.OpenId, request.PlateNo, request.Barcode, "", request.CouponID, request.IsUseBonus, request.ChooseBonus, request.IsUseMallAllowance, request.IsUseVipRights, request.IsUseOtherRights, (Enum.PayType)request.PayType, request.ReturnUrl, request.otherCouponCodes, request.otherCouponValue, orderID: request.OrderID);
            return result;
        }
        #endregion

        /// <summary>
        /// 停车费回调
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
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
            //return Mc.Park.Service.Client.ServiceClient.GetInstance.PayParkFeeNotifyAsync(request);
        }

        /// <summary>
        /// 支付中心支付成功回调
        /// </summary>
        /// <param name="notify"></param>
        /// <returns></returns>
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
                (Enum.PayType)notify.PayChannel, user_id: notify.Buyer, payOrderId: notify.PayOrderId);

            result.Code = 1;
            return result;
        }

        /// <summary>
        /// 支付中心退款回调
        /// </summary>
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
        /// 第三方支付平台（停简单）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetPayToWeChatResponse> PayToWeChat(GetPayToWeChatRequest request)
        {
            GetPayToWeChatResponse result = new GetPayToWeChatResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            // result = await parkFeeService.PayToWeChat(request.OrderID, request.NotifyUrl, request.PageUrl);
            return result;
        }

        /// <summary>
        /// 获取缴费详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>       
        [HttpPost]
        [CheckUserToken(false)]
        public async Task<GetParkOrderDetailResponse> GetParkFeeOrderDetail(GetParkOrderDetailRequest request)
        {
            GetParkOrderDetailResponse result = new GetParkOrderDetailResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await parkOrderService.GetParkFeeOrderDetail(request.MallID, request.OrderID, request.OrderTradeNo, UID);
            return result;
            //return Mc.Park.Service.Client.ServiceClient.GetInstance.GetParkOrderDetailAsync(request);
        }

        /// <summary>
        /// 取消车场订单
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>       
        [HttpPost]
        [CheckUserToken]
        public async Task<GetParkOrderDetailResponse> CancelParkFeeOrder(GetParkOrderDetailRequest request)
        {
            GetParkOrderDetailResponse result = new GetParkOrderDetailResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await parkOrderService.CancelParkFeeOrder(request.MallID, UID, request.OrderID);
            return result;
        }

        /// <summary>
        /// 获取缴费列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken(false)]
        public async Task<GetParkOrderListResponse> GetParkFeeOrderListNew(GetParkOrderListRequest request)
        {
            GetParkOrderListResponse result = new GetParkOrderListResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await parkOrderService.GetParkOrderListNew(request.MallID, UID, request.IsCheckInvoice, request.pageIndex, request.pageSize, request.UUID);
            return result;
            //return Mc.Park.Service.Client.ServiceClient.GetInstance.GetParkOrderListAsync(request);
        }

        /// <summary>
        /// 获取缴费列表(申请发票,发票中心)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken(false)]
        public async Task<GetParkOrderListResponse> GetOrderListICenter(GetParkOrderListRequest request)
        {
            GetParkOrderListResponse result = new GetParkOrderListResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await parkOrderService.GetOrderListICenter(request.MallID, UID, request.IsCheckInvoice, request.pageIndex, request.pageSize, request.UUID);
            return result;
            //return Mc.Park.Service.Client.ServiceClient.GetInstance.GetParkOrderListAsync(request);
        }


        /// <summary>
        /// 发票列表 - 客服台
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken(false)]
        public async Task<GetParkOrderListResponse> InvoiceList(GetParkOrderListRequest request)
        {
            GetParkOrderListResponse result = new GetParkOrderListResponse();

            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await parkOrderService.InvoiceList(request.MallID, UID, request.IsCheckInvoice, request.pageIndex, request.pageSize, request.UUID);
            return result;
        }


        /// <summary>
        /// 小程序开票页面 列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken(false)]
        public async Task<GetParkOrderListResponse> GetListICenter(GetParkOrderListRequest request)
        {
            GetParkOrderListResponse result = new GetParkOrderListResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await parkOrderService.GetListICenter(request.MallID, UID, request.IsCheckInvoice, request.pageIndex, request.pageSize, request.UUID);
            return result;
            //return Mc.Park.Service.Client.ServiceClient.GetInstance.GetParkOrderListAsync(request);
        }


        /// <summary>
        /// 获取缴费列表(申请发票)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken(false)]
        public async Task<GetParkOrderListResponse> GetParkOrderListForInvoice(GetParkOrderListRequest request)
        {
            GetParkOrderListResponse result = new GetParkOrderListResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await parkOrderService.GetParkOrderListForInvoice(request.MallID, UID, request.IsCheckInvoice, request.pageIndex, request.pageSize, request.UUID);
            return result;
            //return Mc.Park.Service.Client.ServiceClient.GetInstance.GetParkOrderListAsync(request);
        }

        /// <summary>
        /// 获取缴费列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken(false)]
        public async Task<GetParkOrderListResponse> GetParkFeeOrderList(GetParkOrderListRequest request)
        {
            GetParkOrderListResponse result = new GetParkOrderListResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await parkOrderService.GetParkOrderList(request.MallID, UID, request.IsCheckInvoice, request.pageIndex, request.pageSize, request.UUID);
            return result;
            //return Mc.Park.Service.Client.ServiceClient.GetInstance.GetParkOrderListAsync(request);
        }


        /// <summary>
        /// 获取常用车牌列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken(false)]
        public async Task<CommonPlateListResponse> GetCommonPlateList(CommonPlateListRequest request)
        {
            CommonPlateListResponse result = new CommonPlateListResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await parkUserService.GetCommonPlateList(request.MallID, request.ParkID, UID, request.OpenId, request.UUID, request.CarInputType);
            return result;
            //return Mc.Park.Service.Client.ServiceClient.GetInstance.GetCommonPlateListAsync(request);
        }

        /// <summary>
        /// 获取常用车牌列表V2，删除了2.0版本中默认填上的车牌，因为默认车牌要查用户中心的接口，有可能会卡,而且还会获取广告，所以重新写个新的 add by wulefu 2018-12-19
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken(false)]
        public async Task<CommonPlateListResponse> GetCommonPlateListV2(CommonPlateListRequest request)
        {
            CommonPlateListResponse result = new CommonPlateListResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await parkUserService.GetCommonPlateListV2(request.MallID, request.ParkID, UID, request.OpenId, request.UUID, request.CarInputType);
            return result;
            //return Mc.Park.Service.Client.ServiceClient.GetInstance.GetCommonPlateListAsync(request);
        }

        /// <summary>
        /// 删除车牌列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken(false)]
        public async Task<CommonPlateListResponse> DelCommonPlateList(CommonPlateListRequest request)
        {
            CommonPlateListResponse result = new CommonPlateListResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await parkUserService.DelCommonPlateList(request.MallID, request.ParkID, UID, request.OpenId, request.UUID, request.CarInputType);
            return result;
            // return Mc.Park.Service.Client.ServiceClient.GetInstance.DelCommonPlateListAsync(request);
        }

        /// <summary>
        /// 添加历史车牌
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken(false)]
        public async Task<CommonPlateListResponse> AddCommonPlate(CommonPlateListRequest request)
        {
            CommonPlateListResponse result = new CommonPlateListResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await parkUserService.AddCommonPlateList(request.MallID, request.ParkID, UID, request.OpenId, request.PlateNo, request.UUID, request.CarInputType);
            return result;
        }

        #region 为华润成都万象城加的接口 by wulefu 2018-02-05
        /// <summary>
        /// 获取停车费  by wulefu 2018-02-05
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken(false)]
        public async Task<GetParkFeeResponse> GetParkFeeLimited(GetParkFeeRequest request)
        {
            GetParkFeeResponse result = new GetParkFeeResponse();

            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            
            result = await parkFeeService.GetParkFeeHuaRun(request.MallID, request.ParkID, request.UID, request.OpenId, request.PlateNo, request.Barcode, "", request.CouponID, request.IsUseBonus, request.ChooseBonus, request.IsUseMallAllowance, request.IsUseVipRights, request.IsUseOtherRights, request.IsVerifyWaitPay, otherCouponCodes: request.otherCouponCodes, otherCouponValue: request.otherCouponValue);
            return result;
            //return Mc.Park.Service.Client.ServiceClient.GetInstance.GetParkFeeAsync(request);
        }

        /// <summary>
        /// 获取停车费快照 by wulefu 2018-02-05
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken(false)]
        public async Task<GetParkFeeResponse> GetParkFeeSnapShotLimited(GetParkOrderRequest request)
        {
            GetParkFeeResponse result = new GetParkFeeResponse();

            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await parkFeeService.GetParkFeeSnapShot(request.MallID, request.ParkID, request.UID, request.OrderID);
            return result;
        }

        /// <summary>
        /// 取消车场订单 by wulefu 2018-02-05
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>       
        [HttpPost]
        [CheckUserToken(false)]
        public async Task<GetParkOrderDetailResponse> CancelParkFeeOrderLimited(GetParkOrderDetailRequest request)
        {
            GetParkOrderDetailResponse result = new GetParkOrderDetailResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            //if (Util.LimitedMall.LimitedList.Count(x => x == request.MallID) <= 0)
            //{
            //    result.Code = CodeEnum.ParamsError.GetValue();
            //    result.Message = CodeEnum.ParamsError.GetDesc();
            //    return result;
            //}

            result = await parkOrderService.CancelParkFeeOrder(request.MallID, request.UID, request.OrderID);
            return result;
        }


        /// <summary>
        /// 获取停车券
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken(false)]
        public async Task<GetParkCouponResponse> GetParkCouponLimited(GetParkCouponRequest request)
        {
            GetParkCouponResponse result = new GetParkCouponResponse();

            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            //if (Util.LimitedMall.LimitedList.Count(x => x == request.MallID) <= 0)
            //{
            //    result.Code = CodeEnum.ParamsError.GetValue();
            //    result.Message = CodeEnum.ParamsError.GetDesc();
            //    return result;
            //}

            result = await parkDeduService.GetParkCoupon(request.MallID, request.UID, request.ParkID,request.PageSize);
            return result;
            //return Mc.Park.Service.Client.ServiceClient.GetInstance.GetParkCouponAsync(request);
        }

        /// <summary>
        /// 去重并新增小票记录 by wulefu 2018-02-26
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>       
        [HttpPost]
        [CheckUserToken(false)]
        public async Task<GetTicketResponse> AddTicket(AddTicketRequest request)
        {
            GetTicketResponse result = new GetTicketResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            //if (Util.LimitedMall.LimitedList.Count(x => x == request.MallID) <= 0)
            //{
            //    result.Code = CodeEnum.ParamsError.GetValue();
            //    result.Message = CodeEnum.ParamsError.GetDesc();
            //    return result;
            //}

            result = await ticketService.AddTicket(request.MallID, request.Date, request.Time, request.ShopNo, request.CashNo, request.TradeNo, request.Amount);
            return result;
        }
        
        /// <summary>
        /// 支付停车费
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayParkFeeResponse> PayParkFeeHuaRun(PayParkFeeRequest request)
        {
            PayParkFeeResponse result = new PayParkFeeResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await parkFeeService.PayParkFeeHuaRun(request.MallID, request.ParkID, request.UID, request.OpenId, request.PlateNo, request.Barcode, "", request.CouponID, request.IsUseBonus, request.ChooseBonus, request.IsUseMallAllowance, request.IsUseVipRights, request.IsUseOtherRights, (Enum.PayType)request.PayType, request.ReturnUrl, orderID: request.OrderID,otherCouponCodes:request.otherCouponCodes,otherCouponValue:request.otherCouponValue);
            return result;
        }
        #endregion


        /// <summary>
        /// 获取停车费
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken(false)]
        public async Task<GetParkFeeResponse> GetParkFeeLongFor(GetParkFeeRequest request)
        {
            GetParkFeeResponse result = new GetParkFeeResponse();

            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await parkCustomService.GetParkFeeLongfor(request.MallID, request.ParkID, UID, request.OpenId, request.PlateNo
                , request.Barcode, "", request.CouponID, request.IsUseBonus, request.ChooseBonus
                , request.IsUseMallAllowance, request.IsUseVipRights, request.IsUseOtherRights
                , request.IsVerifyWaitPay, couponName: request.CouponName
                ,otherCouponCodes: request.otherCouponCodes,otherCouponValue:request.otherCouponValue);
            return result;
            //return Mc.Park.Service.Client.ServiceClient.GetInstance.GetParkFeeAsync(request);
        }


        /// <summary>
        /// 获取停车费 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken(false)]
        public async Task<GetParkFeeResponse> GetParkFeeIFC(GetParkFeeRequest request)
        {
            GetParkFeeResponse result = new GetParkFeeResponse();

            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await parkCustomService.GetParkFeeIFC(request.MallID, request.ParkID, UID, request.OpenId, request.PlateNo
                , request.Barcode, "", request.CouponID, request.IsUseBonus, request.ChooseBonus, request.IsUseMallAllowance
                , request.IsUseVipRights, request.IsUseOtherRights, request.IsVerifyWaitPay, couponName: request.CouponName
                , otherCouponCodes: request.otherCouponCodes, otherCouponValue: request.otherCouponValue);
            return result;
            //return Mc.Park.Service.Client.ServiceClient.GetInstance.GetParkFeeAsync(request);
        }

        /// <summary>
        /// Test
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public string Test()
        {
            return "OK";
        }

        /// <summary>
        /// 获取停车费 优惠1.0，小程序初始化接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken(false)]
        public async Task<GetParkFeeDiscountInitResponse> GetFeeDiscountInit(GetParkFeeV3Request request)
        {
            request.UID = UID;
            //request.UID = 1187155;
            var result = await discountService.GetParkFeeDiscountInit(request);
            return result;
        }

        /// <summary>
        /// 获取停车费
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken(false)]
        public async Task<GetParkFeeDiscountInitResponse> GetParkFeeDiscountInit(GetParkFeeV3Request request)
        {
            request.UID = UID;
            //request.UID = 1187155;
            var result = await discountService.GetParkFeeDiscountInit(request);
            return result;
        }

        #region 小程序接口

        /// <summary>
        /// 获取停车费
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken(false)]
        public async Task<GetFeeCheckResponse> GetOnlyFee(GetFeeCheckRequest request)
        {
            var result = await discountService.GetOnlyFee(request);
            return result;
        }


        [HttpPost]
        [CheckUserToken(false)]
        public async Task<CommonPlateListResponse> DelCommonPlates(CommonPlateListRequest request)
        {
            CommonPlateListResponse result = new CommonPlateListResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await parkUserService.DelCommonPlateList(request.MallID, request.ParkID, request.UID, request.OpenId, request.UUID, request.CarInputType);
            return result;
            // return Mc.Park.Service.Client.ServiceClient.GetInstance.DelCommonPlateListAsync(request);
        }

        [HttpPost]
        [CheckUserToken(false)]
        public async Task<GetParkFeeV3Response> GetFeeSnapShot(GetParkFeeV3Request request)
        {
            GetParkFeeV3Response result = new GetParkFeeV3Response();

            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            
            result = await discountService.GetParkFeeSnapShot(request);
            return result;
        }

        [HttpPost]
        [CheckUserToken(false)]
        public async Task<GetParkOrderDetailResponse> CancelOrder(GetParkOrderDetailRequest request)
        {
            GetParkOrderDetailResponse result = new GetParkOrderDetailResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await parkOrderService.CancelParkFeeOrder(request.MallID, request.UID, request.OrderID);
            return result;
        }

        [HttpPost]
        [CheckUserToken(false)]
        public async Task<GetParkOrderDetailResponse> CancelOrderV3(GetParkOrderDetailRequest request)
        {
            GetParkOrderDetailResponse result = new GetParkOrderDetailResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            if(request.UID == 0)
            {
                request.UID = UID;
            }
            result = await parkOrderService.CancelParkFeeOrderV3(request.MallID, request.UID, request.OrderID);
            return result;
        }


        [HttpPost]
        [CheckUserToken(false)]
        public async Task<GetDiscountInitResponse> GetParkFeeDiscount2Init(GetParkFeeV3Request request)
        {
            var result = await discountService.GetParkFeeDiscount2Init(request);
            return result;
        }

        [HttpPost]
        [CheckRequest]
        [CheckUserToken(false)]
        public async Task<GetDiscountInitResponse> GetParkFeeInit(GetParkFeeV3Request request)
        {
            GetDiscountInitResponse result = new GetDiscountInitResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            if(request.UID == 0)
            {
                request.UID = UID;
            }
            result = await discountService.GetParkFeeInit(request);
            return result;
        }


        [HttpPost]
        [CheckUserToken(false)]
        public async Task<PayParkFeeV3Response> PayFeeV3(PayParkFeeV3Request request)
        {
            PayParkFeeV3Response res = new PayParkFeeV3Response();
            res.Code = -3;
            res.Message = "下单失败";
            return res;
            //if (request.UID == 0)
            //{
            //    request.UID = UID;
            //}
            //var result = await discountService.PayParkFee(request);
            //return result;
        }


        /// <summary>
        /// 下单接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken(false)]
        public async Task<PayParkFeeV3Response> PayFeeV31(PayParkFeeV3Request request)
        {
            if (!(await InterceptUtil.Check(Request, request.MallID)))
            {
                return new PayParkFeeV3Response() { Code = -1, Message = "接口已下线"};
            }
            // 日志收集，针对token与传入uid不一致情况
            // 1：有uid没token
            // 2：有uid，有token不对应
            try
            {
                string tag = string.Empty;
                string msg = string.Empty;
                bool canLog = false;
                if (request.Header.Token == null && request.UID > 0)
                {
                    canLog = true;
                    tag = "无token";
                    msg = "无token传uid";
                }
                else if (request.Header.Token != null && UID == 0 && request.UID > 0)
                {
                    canLog = true;
                    tag = "Zero";
                    msg = "token没换到uid";
                }
                else if (request.UID != UID && request.UID !=0)
                {
                    canLog = true;
                    tag = "UID";
                    msg = "token与uid不对应";
                }
                if (canLog)
                {
                    Mallcoo.Extensions.NLogFactory.Instance.Warn($"[PayFeeV31-{tag}]|{msg}|{request.MallID}|{request.ParkID}|{request.UID}|{UID}|{Newtonsoft.Json.JsonConvert.SerializeObject(request)}");
                }
            }
            catch { }
            // 信任token换取的uid。token过期没换到的，同样当游客处理
            // 直接用token换取的UID替换传入的值
            request.UID = UID;
            // 车牌两端存在空格现象。
            try
            {
                request.PlateNo = !string.IsNullOrWhiteSpace(request.PlateNo) ? request.PlateNo.Trim() : "";
            }
            catch (Exception)
            {
                Mallcoo.Extensions.NLogFactory.Instance.Warn($"[PayFeeV31-PlateNo]|{request.MallID}|{request.ParkID}|{request.PlateNo}|{UID}|{Newtonsoft.Json.JsonConvert.SerializeObject(request)}");

            }
            var result = await discountService.PayParkFeeV31(request);
            return result;
        }

        /// <summary>
        /// 下单接口-加密
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken(false)]
        public async Task<PayParkFeeV3Response> PayFeeV31En(EncryptRequest request)
        {
            //PayParkFeeV3Request requestDes = DecryptionHelper.DecryptAndParse<PayParkFeeV3Request>(request);
            //if (requestDes == null)
            //{
            //    PayParkFeeV3Response res = new PayParkFeeV3Response();
            //    res.Code = Mall.Code.CodeEnum.ParamsError.GetValue();
            //    res.Message = Mall.Code.CodeEnum.ParamsError.GetDesc();
            //    return res;
            //}
            if (request.requestDes == null)
            {
                PayParkFeeV3Response res = new PayParkFeeV3Response();
                res.Code = Mall.Code.CodeEnum.ParamsError.GetValue();
                res.Message = Mall.Code.CodeEnum.ParamsError.GetDesc();
                return res;
            }
            PayParkFeeV3Request requestDes = request.requestDes;
            if (!(await InterceptUtil.Check(Request, requestDes.MallID)))
            {
                return new PayParkFeeV3Response() { Code = -1, Message = "接口已下线" };
            }
            // 日志收集，针对token与传入uid不一致情况
            // 1：有uid没token
            // 2：有uid，有token不对应
            try
            {
                string tag = string.Empty;
                string msg = string.Empty;
                bool canLog = false;
                if (requestDes.Header.Token == null && requestDes.UID > 0)
                {
                    canLog = true;
                    tag = "无token";
                    msg = "无token传uid";
                }
                else if (requestDes.Header.Token != null && UID == 0 && requestDes.UID > 0)
                {
                    canLog = true;
                    tag = "Zero";
                    msg = "token没换到uid";
                }
                else if (requestDes.UID != UID && requestDes.UID != 0)
                {
                    canLog = true;
                    tag = "UID";
                    msg = "token与uid不对应";
                }
                if (canLog)
                {
                    Mallcoo.Extensions.NLogFactory.Instance.Warn($"[PayFeeV31-{tag}]|{msg}|{requestDes.MallID}|{requestDes.ParkID}|{requestDes.UID}|{UID}|{Newtonsoft.Json.JsonConvert.SerializeObject(requestDes)}");
                }
            }
            catch { }
            // 信任token换取的uid。token过期没换到的，同样当游客处理
            // 直接用token换取的UID替换传入的值
            requestDes.UID = UID;
            var result = await discountService.PayParkFeeV31(requestDes);
            return result;
        }


        /// <summary>
        /// 添加铜盾交互的下单接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken(false)]
        public async Task<PayParkFeeV3Response> TDPayFeeEnV31En(EncryptRequest request)
        {
            if (request.requestDes == null)
            {
                PayParkFeeV3Response res = new PayParkFeeV3Response();
                res.Code = Mall.Code.CodeEnum.ParamsError.GetValue();
                res.Message = Mall.Code.CodeEnum.ParamsError.GetDesc();
                return res;
            }
            PayParkFeeV3Request requestDes = request.requestDes;
            // 信任token换取的uid。token过期没换到的，同样当游客处理
            // 直接用token换取的UID替换传入的值
            requestDes.UID = UID;
            var result = await discountService.TDPayParkFeeV31(requestDes);
            return result;
        }

        [HttpPost]
        [CheckUserToken(false)]
        public async Task<CommonPlateListResponse> AddCommonPlateNo(CommonPlateListRequest request)
        {
            CommonPlateListResponse result = new CommonPlateListResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await parkUserService.AddCommonPlateList(request.MallID, request.ParkID, request.UID, request.OpenId, request.PlateNo, request.UUID, request.CarInputType);
            return result;
        }

        #endregion

        /// <summary>
        /// 获取停车费
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken(false)]
        public async Task<GetParkFeeV3Response> GetParkFeeV3(GetParkFeeV3Request request)
        {
            request.UID = UID;
            //request.UID = 1187155;
            var result = await discountService.GetParkFee(request);
            return result;
        }
        /// <summary>
        /// 获取快照页
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken(false)]
        public async Task<GetParkFeeV3Response> GetParkFeeSnapShotV3(GetParkFeeV3Request request)
        {
            GetParkFeeV3Response result = new GetParkFeeV3Response();

            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            request.UID = UID;
            result = await discountService.GetParkFeeSnapShot(request);
            return result;
        }


        /// <summary>
        /// 获取停车费
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken(false)]
        public async Task<PayParkFeeV3Response> PayParkFeeV3(PayParkFeeV3Request request)
        {
            request.UID = UID;
            //request.UID = 1187155;
            var result = await discountService.PayParkFee(request);
            return result;
        }
        /// <summary>
        /// 获取订单详情页，带优惠列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken(false)]
        public async Task<GetParkOrderDetailResponse> GetParkFeeOrderDetailV3(GetParkOrderDetailRequest request)
        {
            GetParkOrderDetailResponse result = new GetParkOrderDetailResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await parkOrderService.GetParkFeeOrderDetailV3(request.MallID, request.OrderID, request.OrderTradeNo, UID, request.UUID);
            return result;
        }

        /// <summary>
        /// 查询支付中心订单支付状态
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetPayCenterResponse> HandlePayCenterOrderState(GetPayCenterRequest request)
        {
            GetPayCenterResponse result = new GetPayCenterResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await parkOrderService.HandlePayCenterOrderState(request.OrderTradeNo);
            return result;
        }

        /// <summary>
        /// 查询支付中心订单支付状态
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetPayCenterResponse> GetPayCenterOrderState_New(GetPayCenterRequest request)
        {
            GetPayCenterResponse result = new GetPayCenterResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await parkOrderService.GetPayCenterOrderState_New(request.OrderTradeNo, request.Count);
            return result;
        }

        /// <summary>
        /// 查询支付中心订单支付状态
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetPayCenterResponse> GetPayCenterOrderState(GetPayCenterRequest request)
        {
            GetPayCenterResponse result = new GetPayCenterResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await parkOrderService.GetPayCenterOrderState(request.OrderTradeNo);
            return result;
        }

        [HttpPost]
        public async Task<GetPayCenterResponse> HandleFail(GetPayCenterRequest request)
        {
            GetPayCenterResponse result = new GetPayCenterResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await parkOrderService.HandleFail(request.OrderTradeNo);
            return result;
        }

        //[HttpPost]
        //public async Task<GetParkOrderDetailResponse> CreateRefundOrder(GetParkOrderDetailRequest request)
        //{
        //    GetParkOrderDetailResponse result = new GetParkOrderDetailResponse();
        //    if (request == null || request.MallID != 10070 || request.UID != 1187155)
        //    {
        //        result.Code = CodeEnum.ParamsError.GetValue();
        //        result.Message = CodeEnum.ParamsError.GetDesc();
        //        return result;
        //    }
        //    result = await parkOrderService.CreateRefundOrder(request.MallID, request.UID, request.OrderTradeNo);
        //    return result;
        //}

        [HttpPost]
        public async Task<Service.ContractModel.ResponseModel> AddParkingFeeDataAfterPayed(AddParkingFeeDataAfterPayedRequest request)
        {
            Service.ContractModel.ResponseModel result = new Service.ContractModel.ResponseModel();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            result = await parkOrderService.AddParkingFeeDataAfterPayed(request);
            return result;
        }
    }
}
