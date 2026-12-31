using Raven.Rpc.HttpProtocol;
using ShoppingMall.Code;
using ShoppingMall.ContractModel;
using ShoppingMall.ContractModel.Category;
using ShoppingMall.ContractModel.Category.Request;
using ShoppingMall.ContractModel.Custom.dto;
using ShoppingMall.ContractModel.Custom.request;
using ShoppingMall.ContractModel.GIS;
using ShoppingMall.ContractModel.OrderModel;
using ShoppingMall.ContractModel.Product;
using ShoppingMall.ContractModel.PutInProduct;
using ShoppingMall.ContractModel.ReturnOrder;
using ShoppingMall.ContractModel.ReturnOrder.Request;
using ShoppingMall.ContractModel.ReturnOrder.Response;
using ShoppingMall.ContractModel.ShoppingService.Express;
using ShoppingMall.ContractModel.ShoppingService.ExpressRequest;
//using Raven.Rpc.IContractModel;
using ShoppingMall.ContractModel.ShoppingService.Order;
using ShoppingMall.ContractModel.ShoppingService.Refund;
using ShoppingMall.ContractModel.ShoppingService.UserInfo;
using ShoppingMall.ContractModel.TiktokApplet.Model;
using ShoppingMall.ContractModel.TiktokApplet.Request;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Service.Client
{
    /// <summary>
    /// 积分商城接口客户端
    /// </summary>
    public partial class APIClient
    {
        #region 接口客户端初始化

        protected static APIClient _instance = null;
        protected RpcHttpClient _client;

        /// <summary>
        /// 获取实例
        /// </summary>
        public static APIClient GetInstance
        {
            get
            {
                if (_instance == null)
                {
                    throw new Exception("请先执行APIClient.Init初始化方法");
                }
                return _instance;
            }
        }

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="client"></param>
        protected APIClient(RpcHttpClient client)
        {
            _client = client;
        }

        /// <summary>
        /// 初始化方法
        /// </summary>
        /// <param name="client"></param>
        public static void Init(RpcHttpClient client)
        {
            _instance = new APIClient(client);
        }

        #endregion

        #region 接口测试
        /// <summary>
        /// 接口测试
        /// </summary>
        /// <returns></returns>
        public string TestInvoke()
        {
            return _client.Get<string>(APIUrl.TestInvoke);
        }
        #endregion

        #region 订单相关接口

        /// <summary>
        /// 积分商城 - 获取‘交易完成’的订单信息 - 提供给定制专用接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<OrderResponse> GetCompletedOrders(GetCompletedOrderRequest request)
        {
            return _client.Post<object, ResponseModel<OrderResponse>>(APIUrl.Shopping_Order_GetCompletedOrders, request);
        }

        /// <summary>
        ///  积分商城 - 批量获取订单信息 - 提供给定制专用接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<OrderResponse> GetOrderInfoBatch(GetOrderInfoBatchRequest request)
        {
            return _client.Post<object, ResponseModel<OrderResponse>>(APIUrl.Shopping_Order_GetOrderInfoBatch, request);
        }

        /// <summary>
        /// 积分商城 - 批量查询退款单信息 - 提供给定制专用接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<ReturnOrderSearchResponse> GetReturnOrderBatch(GetReturnOrderBatchRequest request)
        {
            return _client.Post<object, ResponseModel<ReturnOrderSearchResponse>>(APIUrl.Shopping_ReturnOrder_GetReturnOrderBatch, request);
        }

        /// <summary>
        /// 自动审核自动确认退款
        /// </summary>
        /// <returns></returns>
        public ResponseModel AutoApproveAndDelivered(AutoApproveAndDeliveredRequest request)
        {
            return _client.Post<object, ResponseModel>(APIUrl.ReturnOrder_AutoApproveAndDelivered, request);
        }

        #endregion

        #region 回调通知相关接口
        /// <summary>
        /// 退款完成回调 - 需要签名
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<CodeEnum> RefundNotifySigned(RefundNotifyRequest request)
        {
            return _client.Post<object, ResponseModel<CodeEnum>>(APIUrl.Shopping_Notify_RefundNotifySigned, request);
        }
        #endregion

        #region 自动退款
        /// <summary>
        /// 自动退款 - 需要签名
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<AutoRefundModel> AutoRefundSigned(AutoRefundRequest request)
        {
            return _client.Post<object, ResponseModel<AutoRefundModel>>(APIUrl.Shopping_ReturnOrder_AutoRefundSigned, request);
        }
        /// <summary>
        /// 批量自动退款 - 需要签名
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<AutoRefundBatchResponse> AutoRefundBacth(AutoRefundBatchRequest request)
        {
            return _client.Post<object, ResponseModel<AutoRefundBatchResponse>>(APIUrl.Shopping_ReturnOrder_AutoRefundBatch, request);
        }
        #endregion

        #region 自动退款（适用于已有退款单时，去创建支付单及做后续流程处理），需要签名
        /// <summary>
        /// 自动退款（适用于已有退款单时，去创建支付单及做后续流程处理），需要签名
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel AutoRefundPaySigned(AutoRefundPayRequest request)
        {
            return _client.Post<object, ResponseModel>(APIUrl.Shopping_ReturnOrder_AutoRefundPaySigned, request);
        }
        #endregion


        #region 创建退款单（适用于申请退款动作，不包含退款成功动作），需要签名
        /// <summary>
        /// 创建退款单（适用于申请退款动作，不包含退款成功动作），需要签名
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<AutoRefundModel> AddRefundOrderSigned(AutoRefundRequest request)
        {
            return _client.Post<object, ResponseModel<AutoRefundModel>>(APIUrl.Shopping_ReturnOrder_AddRefundOrderSigned, request);
        }
        #endregion

        #region 驳回退款单（适用于申请退款后的审核驳回），需要签名
        /// <summary>
        /// 驳回退款单（适用于申请退款后的审核驳回），需要签名
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel RefundOrderRejectSigned(RefundOrderRejectRequest request)
        {
            return _client.Post<object, ResponseModel>(APIUrl.Shopping_ReturnOrder_RefundOrderRejectSigned, request);
        }
        #endregion

        #region 物流相关接口

        /// <summary>
        /// 获取物流公司
        /// </summary>
        /// <returns></returns>
        public ResponseModel<List<ExpressComponyResponse>> GetExpressCompony()
        {
            return _client.Get<ResponseModel<List<ExpressComponyResponse>>>(APIUrl.Shopping_Express_GetExpressCompony);
        }

        /// <summary>
        /// 获取物流信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<ExpressFollowResponse> GetExpressFollows(ExpressFollowRequest request)
        {
            return _client.Post<ExpressFollowRequest, ResponseModel<ExpressFollowResponse>>(APIUrl.Shopping_Express_GetExpressFollows, request);
        }

        /// <summary>
        /// 保存物流相关信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel SaveExpresses(ExpressRequest request)
        {
            return _client.Post<ExpressRequest, ResponseModel>(APIUrl.Shopping_Express_SaveExpresses, request);
        }

        /// <summary>
        /// 自动识别物流号
        /// </summary>
        /// <param name="num"></param>
        /// <returns></returns>
        public async Task<ResponseModel<AutoExpressNumberResponse>> AutoExpressNumber(string num)
        {
            return await _client.PostAsync<ExpressRequest, ResponseModel<AutoExpressNumberResponse>>(APIUrl.Shopping_Express_AutoNumber + "?num=" + num, null);
        }
        #endregion

        #region 库存投放
        /// <summary>
        /// 库存投放
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<PutInProductResponse> PutInProduct(PutInProductRequest request)
        {
            return _client.Post<PutInProductRequest, ResponseModel<PutInProductResponse>>(APIUrl.PutInProduct_Put, request);
        }

        /// <summary>
        /// 获取库存投放记录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<GetPutInProductResponse> GetPutInProduct(GetPutInProductRequest request)
        {
            return _client.Post<GetPutInProductRequest, ResponseModel<GetPutInProductResponse>>(APIUrl.PutInProduct_Get, request);
        }

        #endregion

        #region 分类相关
        /// <summary>
        /// 获取精选分类
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public ResponseModel<List<CategoryCustomerModel>> GetCategoryChosen(long mallId)
        {
            return _client.Get<ResponseModel<List<CategoryCustomerModel>>>(APIUrl.CategoryChosen_Get + "?mallId=" + mallId);
        }
        /// <summary>
        /// 获取聚合分类
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public ResponseModel<List<CategoryCustomerModel>> GetProductChosenCategory(long mallId)
        {
            return _client.Get<ResponseModel<List<CategoryCustomerModel>>>(APIUrl.ProductChosenCategory_Get + "?mallId=" + mallId);
        }

        /// <summary>
        /// 商品普通 获取父级分类
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel<List<CategoryCustomerDTO>>> GetParentCategoryList(GetParentCategoryRequest request)
        {
            return await _client.PostAsync<object, ResponseModel<List<CategoryCustomerDTO>>>(APIUrl.Shopping_Category_Parent, request);

        }

        /// <summary>
        /// 商品普通 获取子级分类
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel<List<CategoryCustomerDTO>>> GetChildrenCategoryList(GetChildrenCategoryRequest request)
        {
            return await _client.PostAsync<object, ResponseModel<List<CategoryCustomerDTO>>>(APIUrl.Shopping_Category_Children, request);

        }
        #endregion

        #region 用户收货地址相关接口

        /// <summary>
        /// 根据ID获取一条用户收货地址
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<UserAddressResponse> UserAddress_GetOneByID(UserAddressGetOneByIDRequest request)
        {
            return _client.Post<object, ResponseModel<UserAddressResponse>>(APIUrl.Shopping_UserInfo_GetOneByID, request);
        }

        /// <summary>
        /// 根据UID获取用户收货地址列表，默认更新时间倒排
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<UserAddressListResponse> UserAddress_GetListByUID(UserAddressGetListByUIDRequest request)
        {
            return _client.Post<object, ResponseModel<UserAddressListResponse>>(APIUrl.Shopping_UserInfo_GetListByUID, request);
        }

        #endregion

        #region 商品相关接口

        /// <summary>
        /// 获取商品详情微信小程序太阳码
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel<GetWxShortCodeDTO>> GetWxShortCode(GetWxShortCodeRequest request)
        {
            return await _client.PostAsync<object, ResponseModel<GetWxShortCodeDTO>>(APIUrl.Shopping_Product_WxShortCode, request);
        }

        /// <summary>
        /// 获取商品列表 返回销售价最低的sku价格
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel<List<GetProductListDTO>>> GetListForSumPriceLowest(GetProductListRequest request)
        {
            return await _client.PostAsync<object, ResponseModel<List<GetProductListDTO>>>(APIUrl.Shopping_Product_GetListForSumPriceLowest, request);
        }

        /// <summary>
        /// 获取商品详情 返回销售价最低的sku价格
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel<GetProductDTO>> GetDetailForSumPriceLowest(GetDetailRequest request)
        {
            return await _client.PostAsync<object, ResponseModel<GetProductDTO>>(APIUrl.Shopping_Product_GetDetailForSumPriceLowest, request);

        }

        /// <summary>
        /// 获取商品 活动价格
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel<List<GetActivityPriceDTO>>> GetProductActivityPrice(GetActivityPriceRequest request)
        {
            return await _client.PostAsync<object, ResponseModel<List<GetActivityPriceDTO>>>(APIUrl.Shopping_Product_ActivityPrice, request);
        }
        #endregion

        #region GIS
        /// <summary>
        /// 根据经纬度获取 省市区信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel<GetLocatDto>> GetGISLocat(GetLocatRequest request)
        {
            return await _client.PostAsync<object, ResponseModel<GetLocatDto>>(APIUrl.Shopping_GIS_GetLocat, request);
        }
        #endregion

        /// <summary>
        /// 支付回调验签
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel PayNotifyBySign(PayCallBackRequest request)
        {
            return _client.Post<PayCallBackRequest, ResponseModel>(APIUrl.Shopping_Notify_PayNotifySign, request);
        }

        /// <summary>
        /// 订单取消
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel OrderCancel(CancelOrderRequest request)
        {
            return _client.Post<CancelOrderRequest, ResponseModel>(APIUrl.Shopping_Order_Cancel, request);
        }


        #region 批量定制单

        /// <summary>
        /// 批量定制单支付回调验签
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel BCustomPayNotifySign(PayCallBackRequest request)
        {
            return _client.Post<PayCallBackRequest, ResponseModel>(APIUrl.Shopping_Notify_BCustomPayNotifySign, request);
        }

        /// <summary>
        /// 批量定制单取消
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel BatchCustomOrderCancel(CancelOrderRequest request)
        {
            return _client.Post<CancelOrderRequest, ResponseModel>(APIUrl.Shopping_BatchCustomOrder_Cancel, request);
        }
        /// <summary>
        /// 批量下单退款 确认打款
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel BCustomDelivered(BCustomDeliveredRequest request)
        {
            return _client.Post<BCustomDeliveredRequest, ResponseModel>(APIUrl.Shopping_BatchCustomReturnOrder_Delivered, request);
        }

        /// <summary>
        /// 批量下单退款回调
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel BCustomRefundNotifySigned(RefundNotifyRequest request)
        {
            return _client.Post<RefundNotifyRequest, ResponseModel>(APIUrl.Shopping_Notify_BCustomRefundNotifySigned, request);
        }


        /// <summary>
        /// 批量下单退款申请
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<BatchCustomReturnOrderDto> BCustomApplyReturnOrder(BCApplyReturnOrderRequest request)
        {
            return _client.Post<BCApplyReturnOrderRequest, ResponseModel<BatchCustomReturnOrderDto>>(APIUrl.Shopping_BatchCustomOrder_ApplyReturn, request);
        }
        #endregion


        #region 抖音小程序

        /// <summary>
        /// 商品审核通知
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public TiktokBaseModel<object> ProductNotify(TiktokProductSyncRequest_bak request)
        {
            return _client.Post<TiktokProductSyncRequest_bak, TiktokBaseModel<object>>(APIUrl.Tiktok_Product_Notify, request);
        }


        /// <summary>
        /// 预下单节点
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public TiktokBaseModel<TiktokPreCreateOrderModel> PreCreateOrder(TiktokNotifyRequest request)
        {
            return _client.Post<TiktokNotifyRequest, TiktokBaseModel<TiktokPreCreateOrderModel>>(APIUrl.Tiktok_Order_PreCreate, request);
        }



        /// <summary>
        /// 退款扩展点
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public TiktokBaseModel<TiktokRefundCallbackModel> RefundCallback(TiktokNotifyRequest request)
        {
            return _client.Post<TiktokNotifyRequest, TiktokBaseModel<TiktokRefundCallbackModel>>(APIUrl.Tiktok_Refund_Callback, request);
        }

        #endregion

        /// <summary>
        /// 自提核销查询订单信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<VerifyQueryModel> VerifyQuery(GetPickUpOrderInfoRequest request)
        {
            return _client.Post<GetPickUpOrderInfoRequest, ResponseModel<VerifyQueryModel>>(APIUrl.Shopping_Order_Verify_Query, request);
        }

        /// <summary>
        /// 自提核销查询订单信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel<VerifyQueryModel>> VerifyQueryAsync(GetPickUpOrderInfoRequest request)
        {
            return await _client.PostAsync<GetPickUpOrderInfoRequest, ResponseModel<VerifyQueryModel>>(APIUrl.Shopping_Order_Verify_Query, request);
        }

        /// <summary>
        /// 自提码验证
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<List<OrderPickUpResult>> Verify(PickUpOrderVerifyRequest request)
        {
            return _client.Post<PickUpOrderVerifyRequest, ResponseModel<List<OrderPickUpResult>>>(APIUrl.Shopping_Order_PickUp_Verify, request);
        }


        /// <summary>
        /// 自提码验证
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel<List<OrderPickUpResult>>> VerifyAsync(PickUpOrderVerifyRequest request)
        {
            return await _client.PostAsync<PickUpOrderVerifyRequest, ResponseModel<List<OrderPickUpResult>>>(APIUrl.Shopping_Order_PickUp_Verify, request);
        }

    }
}
