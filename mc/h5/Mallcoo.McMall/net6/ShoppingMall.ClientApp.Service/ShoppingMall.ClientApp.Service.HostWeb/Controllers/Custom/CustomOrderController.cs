using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.ClientApp.Service.Custom;
using ShoppingMall.ClientApp.Service.HostWeb.Filters;
using ShoppingMall.ClientApp.ServiceModel.Custom.Request;
using ShoppingMall.ClientApp.ServiceModel.Custom.Response;
using System.Web.Http;
using ShoppingMall.ClientApp.ServiceModel.Custom.Order;
using System.Collections.Generic;
using ShoppingMall.ClientApp.Service.HostWeb.Core;
using ShoppingMall.ClientApp.ServiceModel.Custom.Order.Response;
using System.Threading.Tasks;
using ShoppingMall.ClientApp.BusinessModel.Custom;
using ShoppingMall.ClientApp.ServiceModel.Custom.UpdateCustom.Request;
using ShoppingMall.ClientApp.ServiceModel.Custom.UpdateCustom.Response;
using Microsoft.AspNetCore.Mvc;

namespace ShoppingMall.ClientApp.Service.HostWeb.Controllers.Custom
{
    /// <summary>
    /// 定制订单相关
    /// </summary>
    [Route("[controller]/[action]")]
    public class CustomOrderController : BaseApiController
    {

        /// <summary>
        /// 订单确认接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<COrderConfirmResponse>> OrderConfirm(COrderConfirmRequest request)
        {
            return await CustomOrderService.GetInstance.OrderConfirm(request, MallID, UID);
        }

        /// <summary>
        /// 订单提交
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<OrderSubmitInfoSModel>> OrderSubmit(COrderSubmitRequest request)
        {
            return await CustomOrderService.GetInstance.OrderSubmit(request, MallID, UID, WebConfig.CompletePay_Url, WebConfig.Pay_ExpireMintues);
        }

        /// <summary>
        /// 订单提交-线下打款
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<OrderSubmitInfoSModel>> OrderSubmitByRemit(COrderSubmitRequest request)
        {
            return await CustomOrderService.GetInstance.OrderSubmit(request, MallID, UID, WebConfig.CompletePay_Url, WebConfig.Pay_ExpireMintues, true);
        }


        /// <summary>
        /// 获取用户订单列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public ResponseModel<List<CustomOrderListModel>> GetList(GetCustomOrderListRequest request)
        {
            return CustomOrderInfoService.GetInstance.GetList(request, MallID, UID, null, WebConfig.Pay_ExpireMintues, WebConfig.OrderAutoAcceptDay);
        }

        /// <summary>
        /// 获取用户订单详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public ResponseModel<CustomOrderInfoModel> GetDetail(GetCustomDetailRequest request)
        {
            return CustomOrderInfoService.GetInstance.GetDetail(request, MallID, UID, WebConfig.Pay_ExpireMintues, WebConfig.OrderAutoAcceptDay);
        }

        /// <summary>
        /// 订单确认收货
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public ResponseModel OrderReceipt(OrderReceiptRequest request)
        {
            return CustomOrderService.GetInstance.OrderReceipt(request, MallID, UID);
        }


        /// <summary>
        /// 获取订单商品3D预览数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public ResponseModel<GetOrderPreDataModel> GetPreData(GetOrderPreDataRequest request)
        {
            return CustomOrderService.GetInstance.GetPreData(request);
        }

        /// <summary>
        /// 个人中心获取订单数据统计
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public ResponseModel<GetOrderStatisticsModel> GetOrderStatistics(long mallID)
        {
            return CustomOrderService.GetInstance.GetOrderStatistics(mallID, UID);
        }

        /// <summary>
        /// 订单列表获取交易曲线图概览数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public ResponseModel<GetOverViewByOrderModel> GetOverView(GetOverViewByOrderRequest request)
        {
            return CustomOrderService.GetInstance.GetOverView(request);
        }

        /// <summary>
        /// 订单列表获取 交易曲线图数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public ResponseModel<List<GetCurveDataModel>> GetCurveData(GetCurveDataByOrderRequest request)
        {
            return CustomOrderService.GetInstance.GetCurveData(request);
        }

        /// <summary>
        /// 实时获取选择优惠券的实际优惠金额 (包括积分抵现)
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public ResponseModel<CustomPromotionResult> GetPromotionPrice(GetCustomPromotionPriceRequest param)
        {
            return CustomOrderService.GetInstance.GetPromotionPrice(MallID, UID, param.VCodes, param.ExtendIn, param.DiscountList??string.Empty , param.UseBonus, param.DepositUniqueID, param.Type);
        }


        /// <summary>
        /// 获取订单的DistributCode
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public ResponseModel<GetOrderDistributCodeModel> GetOrderDistributCode(GetOrderDistributCodeRequest request)
        {
            return CustomOrderService.GetInstance.GetOrderDistributCode(request.MallID, request.COrderID, UID);
        }

        #region 物流地址校验
        /// <summary>
        /// 物流地址校验
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public async Task<ResponseModel> AddressCheck(AddressCheckRequest request)
        {
            return await CustomOrderService.GetInstance.AddressCheck(request, UID);
        }
        #endregion

        /// <summary>
        /// 获取用户订单信息（智齿客服）
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public ResponseModel<List<GetUserOrdersModel>> GetUserOrders(GetUserOrdersRequest request)
        {
            return CustomOrderService.GetInstance.GetUserOrders(request, 10);
        }

        #region 修改订单物流信息
        /// <summary>
        /// 修改订单物流信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public ResponseModel UpdateReceiveAddress(UpdateReceiveAddressRequest request)
        {
            return CustomUpdateService.GetInstance.UpdateReceiveAddress(request, UID);
        }
        #endregion

        #region 获取指定订单的定制信息
        /// <summary>
        /// 获取指定订单的定制信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public ResponseModel<GetCustomizeInfoModel> GetCustomizeInfo(GetCustomizeInfoRequest request)
        {
            return CustomUpdateService.GetInstance.GetCustomizeInfo(request, UID);
        }
        #endregion

        #region 定制信息修改
        /// <summary>
        /// 修改定制信息
        /// </summary>
        /// <param name="request">接口入参对象</param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public ResponseModel UpdateCustomizeInfo(UpdateCustomizeInfoRequest request)
        {
            return CustomUpdateService.GetInstance.UpdateCustomizeInfo(request, UID);
        }
        #endregion


        /// <summary>
        /// 订单确认接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<COrderConfirmResponse>> Confirm(ConfirmRequest request)
        {
            return await CustomOrderService.GetInstance.Confirm(request, MallID, UID);
        }

        /// <summary>
        /// 订单提交
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<OrderSubmitInfoSModel>> Submit(COrderSubmitRequest request)
        {
            return await CustomOrderService.GetInstance.Submit(request, MallID, UID, WebConfig.CompletePay_Url, WebConfig.Pay_ExpireMintues);
        }

        /// <summary>
        /// 订单提交-线下打款
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<OrderSubmitInfoSModel>> SubmitByRemit(COrderSubmitRequest request)
        {
            return await CustomOrderService.GetInstance.Submit(request, MallID, UID, WebConfig.CompletePay_Url, WebConfig.Pay_ExpireMintues, true);
        }
    }
}
