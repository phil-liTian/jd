using Mc.Mall.Enum;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using ShoppingMall.ClientApp.BusinessModel;
using ShoppingMall.ClientApp.BusinessModel.Request;
using ShoppingMall.ClientApp.Code;
using ShoppingMall.ClientApp.Service.HostWeb.Core;
using ShoppingMall.ClientApp.Service.HostWeb.Filters;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.ClientApp.ServiceModel.Distribution.Request;
using ShoppingMall.ClientApp.ServiceModel.Request;
using ShoppingMall.ClientApp.ServiceModel.Response;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using Swashbuckle.AspNetCore.Annotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;

namespace ShoppingMall.ClientApp.Service.HostWeb.Controllers
{
    /// <summary>
    /// 订单
    /// </summary>
    [Route("[controller]/[action]")]
    public class OrderController : BaseApiController
    {
        private OrderService orderService;

        private ReturnOrderService returnOrderService;

        private MallConfigService mallConfigService;

        private PayService payService;

        public OrderController()
        {
            orderService = new OrderService();
            returnOrderService = new ReturnOrderService();
            mallConfigService = new MallConfigService();
            payService = new PayService();
        }

        #region 获取订单
        #region 订单列表
        /// <summary>
        /// 获取订单列表
        /// </summary>
        /// <param name="mid"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public ResponseModel<List<OrderListSModel>> GetList(int orderType, int pi = 0, int ps = 10, DeliveryChannelType platform = 0)
        {
            //long uid = 1811372;

            List<OrderListSModel> data = orderService.GetList(UID, MallID, orderType, pi, ps, WebConfig.Pay_ExpireMintues, WebConfig.OrderAutoAcceptDay, platform);
            ResponseModel<List<OrderListSModel>> response = new ResponseModel<List<OrderListSModel>>(data);
            return response;
        }
        #endregion

        #region 订单详情
        /// <summary>
        /// 订单详情
        /// </summary>
        /// <param name="orderId"></param>
        /// <param name="orderTradeId"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public ResponseModel<List<OrderSModel>> GetDetail(long? orderId = 0, long? orderTradeId = 0, string orderTradeNo = null)
        {
            return orderService.GetDetailExt(UID, orderId, orderTradeId, orderTradeNo, MallID, WebConfig.Pay_ExpireMintues, WebConfig.OrderAutoAcceptDay);
        }

        #endregion
        #endregion

        #region 订单确认及提交相关
        #region 选择优惠券 实时获取优惠金额包括会员等级折扣
        /// <summary>
        /// 实时获取选择优惠券的实际优惠金额
        /// </summary>
        /// <param name="extendIn"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public ResponseModel<List<PromotionSResponse>> GetPromotionPrice(GetPromotionPriceRequest param)
        {
            var result = new ResponseModel<List<PromotionSResponse>>();
            try
            {
                var res = orderService.GetPromotionPrice(MallID, UID, param.VCodes, param.ExtendIn, param.DiscountList);
                result.Code = CodeEnum.Success;
                result.Data = res.Item1;
            }
            catch (Exception e)
            {
                result.Code = CodeEnum.Error;
                result.Message = e.Message;
            }
            return result;
        }

        /// <summary>
        /// 实时获取选择优惠券的实际优惠金额 新接口 包括补差提示
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public ResponseModel<PromotionResult> GetPromotionPriceWithTips(GetPromotionPriceRequest param)
        {
            return orderService.GetPromotionPriceNew(param, MallID, UID, false);
        }
        /// <summary>
        /// 实时获取选择优惠券的实际优惠金额 新接口 包括补差提示
        /// 拼团专用
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public ResponseModel<PromotionResult> GetPromotionPriceForGroup(GetPromotionPriceRequest param)
        {
            return orderService.GetPromotionPriceNew(param, MallID, UID, true);
        }

        #endregion

        #region 根据商品id和规格id获取Product（确认订单页面展示数据）

        /// <summary>
        /// 根据商品id和规格id获取Product（确认订单页面展示数据）
        /// </summary>
        /// <param name="shoppingCartIdsStr">购物车ID（多个用,分割）</param>
        /// <param name="productId">商品Id</param>
        /// <param name="propertyValueIds">商品规格值</param>
        /// <param name="quantity">商品购买数量</param>
        /// <param name="addrId">用户收货地址主键</param>
        /// <param name="backupfield1">备用字段1</param>
        /// <param name="backupfield2">备用字段2</param>
        /// <returns></returns>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public ResponseModel<OrderConfirmResponse> OrderConfirm(string shoppingCartIdsStr = null, string propertyValueIds = null, long? productId = null
            , int? quantity = null, long? addrId = null, string backupfield1 = null, string backupfield2 = null, bool supportSeckill = false
            , string distributerNo = null, long daid = 0)
        {
            return orderService.OrderConfirm(UID, MallID, shoppingCartIdsStr, productId, propertyValueIds, quantity, addrId, backupfield1, backupfield2, supportSeckill, distributerNo, daid);
        }
        #endregion



        /// <summary>
        /// 刷新所有没有VCode的提货券数据
        /// 注：因为monogodb低版本驱动的问题，在新增数据后立即修改该条数据可能会修改失败
        /// </summary>
        /// <returns></returns>
        //[HttpGet]
        //public ResponseModel<List<string>> FlushVCode()
        //{
        //    return orderService.FlushCouponVCode();
        //}

        #region 订单提交

        /// <summary>
        /// 提交订单(老)
        /// </summary>
        /// <param name="shoppingCartIds"></param>
        /// <param name="addrId"></param>
        /// <param name="itemsStr"></param>
        /// <param name="guid"></param>
        /// <param name="identityName"></param>
        /// <param name="identityNo"></param>
        /// <param name="dataSource"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost("/order/submit")]
        public ResponseModel<OrderSubmitInfoSModel> OrderSubmit(string shoppingCartIds, long? addrId, string itemsStr, string guid
            , string identityName = "", string identityNo = "", DataSource dataSource = Mc.Mall.Enum.DataSource.Web)
        {
            var request = new OrderSubmitRequest
            {
                addrId = addrId,
                dataSource = dataSource,
                guid = guid,
                identityName = identityName,
                identityNo = identityNo,
                itemsStr = itemsStr,
                promotionData = "",
                shoppingCartIds = shoppingCartIds
            };
            return orderService.OrderSubmitPre(request, UID, MallID, WebConfig.CompletePay_Url, WebConfig.Pay_ExpireMintues);
        }

        /// <summary>
        /// 订单提交
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public ResponseModel<OrderSubmitInfoSModel> OrderSubmit(OrderSubmitRequest request)
        {
            //long uid = 1873838;
            return orderService.OrderSubmitPre(request, UID, MallID, WebConfig.CompletePay_Url, WebConfig.Pay_ExpireMintues);
        }

        #endregion

        #region 订单预检查
        /// <summary>
        /// 订单预检查
        /// </summary>
        /// <param name="productId"></param>
        /// <param name="skuId"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public ResponseModel<OrderPreCheckResponse> OrderPreCheck(long productId, string skuId = "")
        {
            return orderService.OrderPreCheck(UID, MallID, productId, skuId);
        }

        #endregion

        #endregion

        #region 确认收货
        /// <summary>
        /// 确认收货
        /// </summary>
        /// <param name="orderId">订单Id</param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public ResponseModel ConfirmReceive(long orderId)
        {
            return orderService.ConfirmReceive(UID, orderId, MallID);
        }
        #endregion

        #region 取消订单
        /// <summary>
        /// 取消订单
        /// </summary>
        /// <param name="orderTradeId">订单交易Id</param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public ResponseModel CancelOrder(long orderTradeId)
        {
            return orderService.CancelOrder(UID, MallID, orderTradeId);
        }
        #endregion

        #region 退单相关

        #region 申请退单（对已支付订单，根据订单（各商家订单），做退单）

        /// <summary>
        /// 申请退款获取数据 -老逻辑
        /// </summary>
        /// <param name="orderId"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public ResponseModel<OrderSModel> GetOrderById(long orderId)
        {
            return returnOrderService.GetOrderById(MallID, UID, orderId);
        }

        /// <summary>
        /// 申请退款获取数据 -新逻辑
        /// </summary>
        /// <param name="orderId"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public async Task<ResponseModel<OrderDetailSModel>> GetOrderDetailById(long orderDetailId)
        {
            return await returnOrderService.GetOrderDetailById(MallID, UID, orderDetailId);
        }

        /// <summary>
        /// 获取售后原因列表
        /// </summary>
        /// <param name="orderDetailId"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public ResponseModel<GetApplyReasonResponse> GetApplyReason(long orderDetailId)
        {
            //return returnOrderService.GetApplyReason(10296, 1811372, orderDetailId);
            return returnOrderService.GetApplyReason(MallID, UID, orderDetailId);
        }

        /// <summary>
        /// 申请退单（对已支付订单，根据订单（各商家订单），做退单）
        /// </summary>
        ///<param name="orderId">订单Id</param>
        ///<param name="returnNote">退货说明</param>
        ///<param name="returnReason">退款原因</param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public async Task<ResponseModel<ApplyReturnOrderModel>> ApplyReturnOrder(long orderId, long orderDetailId, int backQuantity, string returnNote, string returnReason, bool toShoppingCart = false, int returnReasonId = 0, string msgAuthApplyId = "")
        {
            return await returnOrderService.ApplyReturnOrder(UID, MallID, orderId, orderDetailId, backQuantity, returnNote, returnReason, toShoppingCart, returnReasonId, msgAuthApplyId);
        }

        /// <summary>
        /// 用户-确认退货，填写物流单
        /// </summary>
        /// <param name="eCompany"></param>
        /// <param name="eNumber"></param>
        /// <param name="orderId"></param>
        /// <param name="orderDetailId"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public ResponseModel UserDelivered(long eCompany, string eNumber, long returnOrderId)
        {
            return returnOrderService.UserDelivered(UID, MallID, eCompany, eNumber, returnOrderId);
        }

        /// <summary>
        /// 用户取消退款
        /// </summary>
        /// <param name="returnOrderId"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public ResponseModel CancelReturnOrder(long returnOrderId)
        {
            return returnOrderService.CancelReturnOrder(UID, MallID, returnOrderId);
        }

        /// <summary>
        /// 实时获取退款金额
        /// </summary>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public ResponseModel<GetReturnPriceDto> GetReturnPrice(GetReturnPriceRequest request)
        {
            return returnOrderService.GetReturnPrice(UID, request);
        }

        #endregion

        #region 获取退单详情

        /// <summary>
        /// 退款详情
        /// </summary>
        /// <param name="orderId"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public ResponseModel<ApplyRefundResponse> GetApplyReturnOrderDetail(long returnOrderId, long orderId)
        {
            return returnOrderService.GetApplyReturnOrderDetail(MallID, UID, returnOrderId, orderId);
        }

        #endregion

        #endregion

        #region 查看储值卡信息

        /// <summary>
        /// 调用Mallcoo.API从第三方接口中查询储值卡信息
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="orderNo">订单编号</param>
        /// <param name="posNum">交易终端号（POS机号）</param>
        /// <returns></returns>
        [HttpPost]
        [Obsolete]
        public ResponseModel<List<CardViewSModel>> GetPrepaidCardStatus(long mid, string orderNo, string posNum)
        {
            return orderService.GetPrepaidCardStatus(mid, orderNo, posNum);
        }
        #endregion

        #region 订单支付结果查询
        /// <summary>
        /// 查询支付结果
        /// </summary>
        /// <param name="tradeNo">猫酷支付单ID</param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public ResponseModel<OrderPayResultSModel> GetPayResult(string tradeNo)
        {
            return payService.GetPayResult(MallID, tradeNo);
        }
        #endregion

        #region 检查是否可以申请售后超时弹窗提醒

        /// <summary>
        /// 检查是否可以申请售后超时弹窗提醒
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public async Task<ResponseModel<CheckOrderForReturnResponse>> CheckOrderForReturn(CheckOrderForReturnRequest request)
        {
            var result = new ResponseModel<CheckOrderForReturnResponse>();
            try
            {
                result.Data = await orderService.CheckOrderForReturn(request);
            }
            catch (Exception e)
            {

                result.Code = CodeEnum.Error;
                result.Message = e.Message;
            }
            return result;
        }

        #endregion


        /// <summary>
        /// 获取第三方券订单 券码
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public async Task<ResponseModel<List<GetXKCUNOrderVercodeDto>>> GetOrderVercode(GetXKCUNOrderVercodeRequest request)
        {
            return await orderService.GetXKCUNOrderVercode(request);
        }

        /// <summary>
        /// 获取订单开票信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public async Task<ResponseModel<GetOrderInvoiceModel>> GetOrderInvoice(GetOrderInvoiceRequest request)
        {
            request.MallID = MallID;
            return await orderService.GetOrderInvoice(request, UID);
        }


        /// <summary>
        /// 分销员永久绑定
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public ResponseModel DisPermanentBinding(DisPermanentBindingRequest request)
        {
            return orderService.DisPermanentBinding(request, UID);
        }
    }
}