using ShoppingMall.ClientApp.BusinessModel.Request;
using ShoppingMall.ClientApp.BusinessModel.Response;
using ShoppingMall.ClientApp.Service.HostWeb.Core;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.ClientApp.ServiceModel.Product;
using ShoppingMall.ClientApp.ServiceModel.Response;
using ShoppingMall.ClientApp.ServiceModel.Request;
using System;
using System.Collections.Generic;
using ShoppingMall.ClientApp.Service.HostWeb.Filters;
using System.Web.Http;
using System.Threading.Tasks;
using ShoppingMall.ClientApp.Service.BatchCustom;
using ShoppingMall.ClientApp.ServiceModel.BatchCustom;
using ShoppingMall.ClientApp.ServiceModel.Custom.Order;
using ShoppingMall.ClientApp.ServiceModel.Custom.Request;
using ShoppingMall.ClientApp.ServiceModel.BatchCustom.Request;
using ShoppingMall.Web.Util;
using ShoppingMall.ClientApp.ServiceModel.BatchCustom.Response;
using Microsoft.AspNetCore.Mvc;

namespace ShoppingMall.ClientApp.Service.HostWeb.Controllers
{
    /// <summary>
    /// 酒鬼酒 批量定制订单接口
    /// </summary>
    [Route("BatchCustom")]
    public class BatchCustomOrderController : BaseApiController
    {
        private PayService payService;
        private UserInfoService userInfoService;
        public BatchCustomOrderController()
        {
            payService = new PayService();
            userInfoService = new UserInfoService();
        }

        /// <summary>
        /// 订单确认接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [Route("Order/Confirm")]
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<BCOrderConfirmResponse>> OrderConfirm(BCOrderConfirmRequest request)
        {
            return await BCustomOrderService.GetInstance.OrderConfirm(request, MallID, UID);
        }

        /// <summary>
        /// 订单提交
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [Route("Order/Submit")]
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<OrderSubmitInfoSModel>> OrderSubmit(BCOrderSubmitRequest request)
        {
            return await BCustomOrderService.GetInstance.OrderSubmit(request, MallID, UID, WebConfig.BCCompletePay_Url, WebConfig.Pay_ExpireMintues);
        }

        /// <summary>
        /// 订单提交-线下打款
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [Route("Order/SubmitByRemit")]
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<OrderSubmitInfoSModel>> OrderSubmitByRemit(BCOrderSubmitRequest request)
        {
            return await BCustomOrderService.GetInstance.OrderSubmit(request, MallID, UID, WebConfig.BCCompletePay_Url, WebConfig.Pay_ExpireMintues, true);
        }

        #region 取消订单
        /// <summary>
        /// 取消订单
        /// </summary>
        /// <param name="orderTradeId">订单交易Id</param>
        /// <returns></returns>
        [Route("Order/Cancel")]
        [CheckUserToken]
        [HttpPost]
        public ResponseModel CancelOrder(long orderTradeId)
        {
            return BCustomOrderService.GetInstance.CancelOrder(UID, MallID, orderTradeId);
        }
        #endregion

        /// <summary>
        /// 批量定制单 - 订单列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [Route("Order/GetList")]
        [HttpPost]
        [CheckUserToken]
        public ResponseModel<List<BCOrderListModel>> OrderGetList(GetBCOrderListRequest request)
        {
            return BCustomOrderService.GetInstance.GetList(request, MallID, UID, WebConfig.Pay_ExpireMintues);
        }

        /// <summary>
        /// 批量定制单 - 订单详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [Route("Order/GetDetail")]
        [HttpPost]
        [CheckUserToken]
        public ResponseModel<BCOrderInfoModel> GetDetail(GetBCOrderDetailRequest request)
        {
            return BCustomOrderService.GetInstance.GetDetail(request, MallID, UID, WebConfig.Pay_ExpireMintues);
        }

        #region 批量定制单 - 定制详情

        /// <summary>
        /// 批量定制单 - 定制详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [Route("Order/Summary")]
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<GetBCOrderSummaryResponse>> GetBCOrderSummary(GetBCOrderSummaryRequest request)
        {
            return await BCustomOrderService.GetInstance.GetBCOrderSummary(request, MallID, UID);
        }

        /// <summary>
        /// 批量定制单 - 获取 定制单列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [Route("Order/COrderList")]
        [HttpPost]
        [CheckUserToken]
        public  ResponseModel<List<COrderListModel>> GetCOrderList(GetCustomOrderListRequest request)
        {
            return BCustomOrderService.GetInstance.GetCOrderList(request, MallID, UID, WebConfig.Pay_ExpireMintues,WebConfig.OrderAutoAcceptDay);
        }

        #endregion

        #region 线下支付 - 用户确认打款

        /// <summary>
        /// 线下支付 - 用户确认打款
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [Route("Order/ConfirmRemit")]
        [HttpPost]
        [CheckUserToken]
        public ResponseModel ConfirmPay(PayConfigRequest request)
        {
            return BCustomOrderService.GetInstance.ConfirmRemit(request,MallID, UID);
        }

        #endregion

        #region 判断是否存在批量定制单

        /// <summary>
        /// 判断是否存在批量定制单
        /// </summary>
        /// <returns></returns>
        [Route("User/HasBatchCustom")]
        [HttpPost]
        [CheckUserToken]
        public ResponseModel<bool> HasBatchCustom()
        {
            return BCustomOrderService.GetInstance.HasBatchCustom(MallID, UID);
        }
        #endregion

        #region 订单支付结果查询
        /// <summary>
        /// 查询支付结果
        /// </summary>
        /// <param name="tradeNo">猫酷支付单ID</param>
        /// <returns></returns>
        [Route("Order/GetPayResult")]
        [CheckUserToken]
        [HttpPost]
        public ResponseModel<BCOrderPayResultSModel> GetPayResult(string tradeNo)
        {
            return payService.GetBCPayResult(MallID, tradeNo);
        }
        #endregion

        /// <summary>
        ///保存发票信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        [Route("SaveInvoice")]
        public ResponseModel<UserInvoiceResponse> SaveInvoice(BCUserInvoiceRequest request)
        {
            UserInvoiceRequest req = new UserInvoiceRequest();
            if (request != null) {
                req = ModelConverter.ConvertObject<BCUserInvoiceRequest, UserInvoiceRequest>(request);
            }
            return userInfoService.SaveInvoice(req, request.OrderTradeId, UID, MallID);
        }

        #region 退款相关

        /// <summary>
        /// 获取申请退款详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        [Route("GetApplyOrderReturnDetail")]
        public ResponseModel<ApplyBCReturnOrderDto> GetApplyOrderReturnDetail(ApplyBCReturnOrderRequest request) {
            return BCustomOrderService.GetInstance.GetApplyOrderReturnDetail(request, UID);
        }

        /// <summary>
        /// 申请退款
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        [Route("ApplyReturnOrder")]
        public ResponseModel<BCReturnOrderDto> ApplyReturnOrder(ApplyReturnOrderRequest request) {
            return BCustomOrderService.GetInstance.ApplyReturnOrder(request, UID);
        } 
        
        /// <summary>
        /// 取消退款
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        [Route("CancelOrderRefund")]
        public ResponseModel CancelOrderRefund(CancelBCRefundRequest request) {
            return BCustomOrderService.GetInstance.CancelOrderRefund(request, UID);
        }
        
        /// <summary>
        /// 获取退款详情
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        [Route("GetOrderRefundDetail")]
        public ResponseModel<GetOrderRefundDetailDto> GetOrderRefundDetail(GetOrderRefundDetailRequest request) {
            return BCustomOrderService.GetInstance.GetOrderRefundDetail(request, UID);
        }

        /// <summary>
        /// 获取售后原因列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        [Route("GetApplyReason")]
        public ResponseModel<GetApplyReasonResponse> GetApplyReason(GetApplyReasonRequest request)
        {
            return BCustomOrderService.GetInstance.GetApplyReason(request, UID);
        }

        #endregion
    }
}