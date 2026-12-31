using ShoppingMall.Code;
using ShoppingMall.ContractModel;
using ShoppingMall.ContractModel.ShoppingService.Order;
using ShoppingMall.Service.Repository;
using System;
using ShoppingMall.Entity;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mallcoo.Lib.Enum;
using ShoppingMall.Enum;
using ShoppingMallService.Business;
using ShoppingMall.Service.Repository.Mongo;
using ShoppingMall.Repository;
using ShoppingMall.ContractModel.OrderModel;
using ShoppingMall.ContractModel.XinHe.Response;
using ShoppingMall.ContractModel.XinHe.Request;

namespace ShoppingMall.Service
{
    /// <summary>
    /// 订单 相关Service
    /// </summary>
    public class OrderService
    {
        #region GetInstance
        private static Lazy<OrderService> _lazy = new Lazy<OrderService>(() => { return new OrderService(); });
        public static OrderService GetInstance
        {
            get { return _lazy.Value; }
        }
        private OrderService() { }
        #endregion

        #region 获取‘交易完成’的订单信息

        /// <summary>
        /// 获取‘交易完成’的订单信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<OrderResponse> GetCompletedOrders(GetCompletedOrderRequest request)
        {
            ResponseModel<OrderResponse> response = new ResponseModel<OrderResponse>();

            #region 基础参数校验
            if (request == null || request.MallID <= 0)
            {
                response.Code = CodeEnum.ParamsError.GetValue();
                return response;
            }
            #endregion
            OrderRequest searchRequest = new OrderRequest()
            {
                MallID = request.MallID,
                Status = 8,
                ReceiptTimeStart = request.ReceiptTimeStart,
                ReceiptTimeEnd = request.ReceiptTimeEnd,
                PageIndex = request.pageIndex,
                PageSize = request.pageSize
            };

            response = OrderBusiness.GetInstance.Search(searchRequest);

            return response;
        }

        #endregion

        #region 批量获取订单信息

        /// <summary>
        /// 批量获取订单信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<OrderResponse> GetOrderInfoBatch(GetOrderInfoBatchRequest request)
        {
            ResponseModel<OrderResponse> response = new ResponseModel<OrderResponse>();

            #region 基础参数校验
            if (request == null || request.OrderIds == null || request.OrderIds.Count <= 0)
            {
                response.Code = CodeEnum.ParamsError.GetValue();
                response.Message = "参数异常";
                return response;
            }
            #endregion
            OrderRequest searchRequest = new OrderRequest()
            {
                MallID = request.MallID,
                OrderIds = request.OrderIds,
                PageIndex = 1,
                PageSize = 100
            };

            response = OrderBusiness.GetInstance.Search(searchRequest);

            return response;
        }
        #endregion

        /// <summary>
        /// 订单取消
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel CancelOrder(CancelOrderRequest request)
        {
            var result = new ResponseModel();
            if (request.MallID <= 0 || request.OrderTradeID <= 0 || request.OperatorID <= 0 || string.IsNullOrWhiteSpace(request.Operator))
            {
                result.Code = -1;
                result.Message = "参数错误";
                return result;
            }
            return OrderBusiness.GetInstance.CancelOrder(request.OperatorID, request.Operator, request.MallID, request.OrderTradeID);
        }

        /// <summary>
        /// 根据支付单号获取订单商户支付金额
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<List<XinHeGetOrderShopModel>> GetOrderShopPayAmount(XinHeGetOrderShopRequest request)
        {
            if (request.MallID < 1000 || string.IsNullOrWhiteSpace(request.PayOrderID))
            {
                return ResponseModel<List<XinHeGetOrderShopModel>>.Fail("参数错误");
            }
            return OrderBusiness.GetInstance.GetOrderShopPayAmount(request);
        }

        /// <summary>
        /// 根据支付中心退款单ID 获取退单商户支付金额
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<XinHeGetRefundShopModel> GetRefundShopPayAmount(XinHeGetRefundShopRequest request)
        {
            if (request.MallID < 1000 || string.IsNullOrWhiteSpace(request.RefundOrderID))
            {
                return ResponseModel<XinHeGetRefundShopModel>.Fail("参数错误");
            }
            return OrderBusiness.GetInstance.GetRefundShopPayAmount(request);
        }
    }
}
