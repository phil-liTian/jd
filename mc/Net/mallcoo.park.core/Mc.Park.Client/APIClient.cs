using Mc.Park.DiscountService.ContractModel;
using Mc.Park.Service.ContractModel;
using Raven.Rpc.HttpProtocol;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Client
{
    /// <summary>
    /// 接口客户端
    /// </summary>
    public partial class APIClient
    {
        private static APIClient _instance = null;
        private RpcHttpClient _client;
        private Func<string> tokenFunc;

        /// <summary>
        /// 获取实例
        /// </summary>
        public static APIClient GetInstance
        {
            get
            {
                if (_instance == null)
                {
                    throw new Exception("请先执行ParkAPIClient.Init初始化方法");
                }
                return _instance;
            }
        }

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="client"></param>
        private APIClient(RpcHttpClient client)
        {
            _client = client;
            _client.RequestContentDataHandler += APIClient_RequestContentDataHandler;
            _client.OnRequest += _client_OnRequest;
            _client.OnResponse += _client_OnResponse;
            _client.OnError += _client_OnError;

        }

        private void _client_OnError(Exception ex, System.Net.Http.HttpRequestMessage request, RpcContext rpcContext)
        {
            ;
        }

        private void _client_OnResponse(System.Net.Http.HttpResponseMessage response, RpcContext rpcContext)
        {
            ;
        }

        private void _client_OnRequest(System.Net.Http.HttpRequestMessage request, Raven.Rpc.HttpProtocol.RpcContext rpcContext)
        {
            var content = request.Content;
            ;
        }

        private void APIClient_RequestContentDataHandler(ref object data)
        {
            if (tokenFunc != null)
            {
                var reqModel = (data as RequestModel);
                if (reqModel != null)
                {
                    reqModel.Header.Token = tokenFunc();
                }
            }
        }

        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="client"></param>
        public static void Init(RpcHttpClient client)
        {
            _instance = new APIClient(client);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="tokenFunc"></param>
        public void RegisterTokenFunc(Func<string> tokenFunc)
        {
            this.tokenFunc = tokenFunc;
        }

        #region 获取停车场列表

        /// <summary>
        /// 获取停车场列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetParkListResponse GetParkList(GetParkListRequest request)
        {
            var res = _client.Post<GetParkListRequest, GetParkListResponse>(APIUrl.ParkList, request);

            return res;
        }

        /// <summary>
        /// 获取停车场列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<GetParkListResponse> GetParkListAsync(GetParkListRequest request)
        {
            var res = _client.PostAsync<GetParkListRequest, GetParkListResponse>(APIUrl.ParkList, request);

            return res;
        }

        /// <summary>
        /// 获取停车场列表(首页下拉)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<GetParkListResponse> GetParkIndexListAsync(GetParkListRequest request)
        {
            var res = _client.PostAsync<GetParkListRequest, GetParkListResponse>(APIUrl.ParkIndexList, request);

            return res;
        }

        #endregion

        #region 获取停车场列详情

        /// <summary>
        /// 获取停车场列详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetParkResponse GetParkDetail(GetParkRequest request)
        {
            var res = _client.Post<GetParkRequest, GetParkResponse>(APIUrl.ParkDetail, request);

            return res;
        }

        /// <summary>
        /// 获取停车场列详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<GetParkResponse> GetParkDetailAsync(GetParkRequest request)
        {
            var res = _client.PostAsync<GetParkRequest, GetParkResponse>(APIUrl.ParkDetail, request);

            return res;
        }


        /// <summary>
        /// 获取停车场基本信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<GetParkResponse> GetParkBaseInfoAsync(GetParkDetailRequest request)
        {
            var res = _client.PostAsync<GetParkDetailRequest, GetParkResponse>(APIUrl.ParkBaseInfo, request);

            return res;
        }


        /// <summary>
        /// 获取停车场基本信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<GetParkResponse> GetParkBaseInfoWithoutDescAsync(GetParkDetailRequest request)
        {
            var res = _client.PostAsync<GetParkDetailRequest, GetParkResponse>(APIUrl.ParkBaseInfoWithoutDesc, request);

            return res;
        }


        #endregion

        #region 获取停车费信息
        /// <summary>
        /// 获取停车费信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetParkFeeResponse GetParkFee(GetParkFeeRequest request)
        {
            var res = _client.Post<GetParkFeeRequest, GetParkFeeResponse>(APIUrl.GetParkFee, request);

            return res;
        }

        /// <summary>
        /// 获取停车费信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<GetParkFeeResponse> GetParkFeeAsync(GetParkFeeRequest request)
        {
            var res = _client.PostAsync<GetParkFeeRequest, GetParkFeeResponse>(APIUrl.GetParkFee, request);

            return res;
        }


        /// <summary>
        /// 获取停车费信息(初始化)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<GetParkFeeDiscountInitResponse> GetParkFeeInitAsync(GetParkFeeRequest request)
        {
            var res = _client.PostAsync<GetParkFeeRequest, GetParkFeeDiscountInitResponse>(APIUrl.GetParkFeeInit, request);

            return res;
        }

        #endregion

        #region 获取费用快照
        /// <summary>
        /// 获取费用快照
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetParkFeeResponse GetParkFeeSnapShot(GetParkOrderRequest request)
        {
            var res = _client.Post<GetParkOrderRequest, GetParkFeeResponse>(APIUrl.GetParkFeeSnapShot, request);

            return res;
        }

        /// <summary>
        /// 获取费用快照
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<GetParkFeeResponse> GetParkFeeSnapShotAsync(GetParkOrderRequest request)
        {
            var res = _client.PostAsync<GetParkOrderRequest, GetParkFeeResponse>(APIUrl.GetParkFeeSnapShot, request);

            return res;
        }

        public Task<GetParkFeeV3Response> GetParkFeeSnapShotV3tAsync(GetParkFeeV3Request request)
        {
            var res = _client.PostAsync<GetParkFeeV3Request, GetParkFeeV3Response>(APIUrl.GetParkFeeSnapShotV3, request);

            return res;
        }
        #endregion

        #region 生成线下停车费订单
        /// <summary>
        /// 生成线下停车费订单
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public SetParkFeeResponse SetParkFee(SetParkFeeRequest request)
        {
            var res = _client.Post<SetParkFeeRequest, SetParkFeeResponse>(APIUrl.SetParkFee, request);

            return res;
        }

        /// <summary>
        /// 生成线下停车费订单
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<SetParkFeeResponse> SetParkFeeAsync(SetParkFeeRequest request)
        {
            var res = _client.PostAsync<SetParkFeeRequest, SetParkFeeResponse>(APIUrl.SetParkFee, request);

            return res;
        }
        #endregion

        #region 获取停车券
        /// <summary>
        /// 获取停车券
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetParkCouponResponse GetParkCoupon(GetParkCouponRequest request)
        {
            var res = _client.Post<GetParkCouponRequest, GetParkCouponResponse>(APIUrl.GetParkCoupon, request);

            return res;
        }

        /// <summary>
        /// 获取停车券
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<GetParkCouponResponse> GetParkCouponAsync(GetParkCouponRequest request)
        {
            var res = _client.PostAsync<GetParkCouponRequest, GetParkCouponResponse>(APIUrl.GetParkCoupon, request);

            return res;
        }
        #endregion

        #region 获取停车券使用信息
        /// <summary>
        /// 获取停车券使用信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetCouponUseInfoResponse GetCouponUseInfo(GetCouponUseInfoRequest request)
        {
            var res = _client.Post<GetCouponUseInfoRequest, GetCouponUseInfoResponse>(APIUrl.GetCouponUseInfo, request);

            return res;
        }

        /// <summary>
        /// 获取停车券使用信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<GetCouponUseInfoResponse> GetCouponUseInfoAsync(GetCouponUseInfoRequest request)
        {
            var res = _client.PostAsync<GetCouponUseInfoRequest, GetCouponUseInfoResponse>(APIUrl.GetCouponUseInfo, request);

            return res;
        }
        #endregion

        #region 获取常用车牌
        /// <summary>
        /// 获取常用车牌
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public CommonPlateListResponse GetCommonPlateList(CommonPlateListRequest request)
        {
            var res = _client.Post<CommonPlateListRequest, CommonPlateListResponse>(APIUrl.CommonPlateList, request);

            return res;
        }

        /// <summary>
        /// 获取常用车牌
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<CommonPlateListResponse> GetCommonPlateListAsync(CommonPlateListRequest request)
        {
            var res = _client.PostAsync<CommonPlateListRequest, CommonPlateListResponse>(APIUrl.CommonPlateList, request);

            return res;
        }
        #endregion


        #region 获取常用车牌V2
        /// <summary>
        /// 获取常用车牌
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public CommonPlateListResponse GetCommonPlateListV2(CommonPlateListRequest request)
        {
            var res = _client.Post<CommonPlateListRequest, CommonPlateListResponse>(APIUrl.CommonPlateListV2, request);

            return res;
        }

        /// <summary>
        /// 获取常用车牌
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<CommonPlateListResponse> GetCommonPlateListV2Async(CommonPlateListRequest request)
        {
            var res = _client.PostAsync<CommonPlateListRequest, CommonPlateListResponse>(APIUrl.CommonPlateListV2, request);

            return res;
        }
        #endregion

        #region 删除常用车牌
        /// <summary>
        /// 删除常用车牌
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public CommonPlateListResponse DelCommonPlateList(CommonPlateListRequest request)
        {
            var res = _client.Post<CommonPlateListRequest, CommonPlateListResponse>(APIUrl.CommonPlateList, request);

            return res;
        }

        /// <summary>
        /// 删除常用车牌
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<CommonPlateListResponse> DelCommonPlateListAsync(CommonPlateListRequest request)
        {
            var res = _client.PostAsync<CommonPlateListRequest, CommonPlateListResponse>(APIUrl.DelCommonPlateList, request);

            return res;
        }
        #endregion

        #region 支付停车费
        /// <summary>
        /// 支付停车费
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetParkOrderResponse PayParkFee(GetParkOrderRequest request)
        {
            var res = _client.Post<GetParkOrderRequest, GetParkOrderResponse>(APIUrl.PayParkFee, request);

            return res;
        }

        /// <summary>
        /// 支付停车费
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<GetParkOrderResponse> PayParkFeeAsync(GetParkOrderRequest request)
        {
            var res = _client.PostAsync<GetParkOrderRequest, GetParkOrderResponse>(APIUrl.PayParkFee, request);

            return res;
        }
        #endregion

        #region 支付停车费V2
        /// <summary>
        /// 支付停车费
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public PayParkFeeResponse PayParkFeeV2(PayParkFeeRequest request)
        {
            var res = _client.Post<PayParkFeeRequest, PayParkFeeResponse>(APIUrl.PayParkFeeV2, request);

            return res;
        }

        /// <summary>
        /// 支付停车费
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<PayParkFeeResponse> PayParkFeeV2Async(PayParkFeeRequest request)
        {
            var res = _client.PostAsync<PayParkFeeRequest, PayParkFeeResponse>(APIUrl.PayParkFeeV2, request);

            return res;
        }

        public Task<PayParkFeeV3Response> PayParkFeeV3Async(PayParkFeeV3Request request)
        {
            var res = _client.PostAsync<PayParkFeeV3Request, PayParkFeeV3Response>(APIUrl.PayParkFeeV3, request);

            return res;
        }
        #endregion

        #region 支付停车费定制
        /// <summary>
        /// 支付停车费
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public PayParkFeeResponse PayParkFeeCustom(PayParkFeeRequest request)
        {
            var res = _client.Post<PayParkFeeRequest, PayParkFeeResponse>(APIUrl.PayParkFeeCustom, request);

            return res;
        }

        /// <summary>
        /// 支付停车费
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<PayParkFeeResponse> PayParkFeeCustomAsync(PayParkFeeRequest request)
        {
            var res = _client.PostAsync<PayParkFeeRequest, PayParkFeeResponse>(APIUrl.PayParkFeeCustom, request);

            return res;
        }
        #endregion

        #region 获取支付订单列表
        /// <summary>
        /// 获取支付订单列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetParkOrderListResponse GetParkOrderList(GetParkOrderListRequest request)
        {
            var res = _client.Post<GetParkOrderListRequest, GetParkOrderListResponse>(APIUrl.ParkFeeOrderList, request);

            return res;
        }

        /// <summary>
        /// 获取支付订单列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<GetParkOrderListResponse> GetParkOrderListAsync(GetParkOrderListRequest request)
        {
            var res = _client.PostAsync<GetParkOrderListRequest, GetParkOrderListResponse>(APIUrl.ParkFeeOrderList, request);

            return res;
        }
        #endregion

        #region 获取支付订单详情
        /// <summary>
        /// 获取支付订单详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetParkOrderDetailResponse GetParkOrderDetail(GetParkOrderDetailRequest request)
        {
            var res = _client.Post<GetParkOrderDetailRequest, GetParkOrderDetailResponse>(APIUrl.ParkFeeOrderDetail, request);

            return res;
        }

        /// <summary>
        /// 获取支付订单详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<GetParkOrderDetailResponse> GetParkOrderDetailAsync(GetParkOrderDetailRequest request)
        {
            var res = _client.PostAsync<GetParkOrderDetailRequest, GetParkOrderDetailResponse>(APIUrl.ParkFeeOrderDetail, request);

            return res;
        }
        #endregion

        #region 获取车辆位置
        /// <summary>
        /// 获取车辆位置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public CarLocationResponse GetCarLocation(CarLocationRequest request)
        {
            var res = _client.Post<CarLocationRequest, CarLocationResponse>(APIUrl.GetCarLocation, request);

            return res;
        }

        /// <summary>
        /// 获取车辆位置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<CarLocationResponse> GetCarLocationAsync(CarLocationRequest request)
        {
            var res = _client.PostAsync<CarLocationRequest, CarLocationResponse>(APIUrl.GetCarLocation, request);

            return res;
        }
        /// <summary>
        /// 获取车辆位置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public CarLocationResponse GetCarLocationNotCheck(CarLocationRequest request)
        {
            var res = _client.Post<CarLocationRequest, CarLocationResponse>(APIUrl.GetCarLocationNotCheck, request);

            return res;
        }

        /// <summary>
        /// 获取车辆位置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<CarLocationResponse> GetCarLocationNotCheckAsync(CarLocationRequest request)
        {
            var res = _client.PostAsync<CarLocationRequest, CarLocationResponse>(APIUrl.GetCarLocationNotCheck, request);

            return res;
        }
        #endregion

        #region 设置会员权益
        /// <summary>
        /// 设置会员权益
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public MemberRightsResponse SetUserRight(MemberRightsRequest request)
        {
            var res = _client.Post<MemberRightsRequest, MemberRightsResponse>(APIUrl.SetUserRight, request);

            return res;
        }

        /// <summary>
        /// 设置会员权益
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<MemberRightsResponse> SetUserRightAsync(MemberRightsRequest request)
        {
            var res = _client.PostAsync<MemberRightsRequest, MemberRightsResponse>(APIUrl.SetUserRight, request);

            return res;
        }
        #endregion

        #region 获取会员权益
        /// <summary>
        /// 获取会员权益
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public MemberRightsResponse GetUserRight(MemberRightsRequest request)
        {
            var res = _client.Post<MemberRightsRequest, MemberRightsResponse>(APIUrl.GetUserRight, request);

            return res;
        }

        /// <summary>
        /// 获取会员权益
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<MemberRightsResponse> GetUserRightAsync(MemberRightsRequest request)
        {
            var res = _client.PostAsync<MemberRightsRequest, MemberRightsResponse>(APIUrl.GetUserRight, request);

            return res;
        }
        #endregion

        #region 发票申领
        /// <summary>
        /// 发票申领
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetInvoiceResponse Apply(GetInvoiceRequest request)
        {
            var res = _client.Post<GetInvoiceRequest, GetInvoiceResponse>(APIUrl.Apply, request);

            return res;
        }

        /// <summary>
        /// 发票申领
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<GetInvoiceResponse> ApplyAsync(GetInvoiceRequest request)
        {
            var res = _client.PostAsync<GetInvoiceRequest, GetInvoiceResponse>(APIUrl.Apply, request);

            return res;
        }
        #endregion

        #region 发票列表
        /// <summary>
        /// 发票列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetInvoiceListResponse List(GetInvoiceListRequest request)
        {
            var res = _client.Post<GetInvoiceListRequest, GetInvoiceListResponse>(APIUrl.List, request);

            return res;
        }

        /// <summary>
        /// 发票列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<GetInvoiceListResponse> ListAsync(GetInvoiceListRequest request)
        {
            var res = _client.PostAsync<GetInvoiceListRequest, GetInvoiceListResponse>(APIUrl.List, request);

            return res;
        }
        #endregion

        #region 发票详情
        /// <summary>
        /// 发票详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetInvoiceResponse Detail(GetInvoiceRequest request)
        {
            var res = _client.Post<GetInvoiceRequest, GetInvoiceResponse>(APIUrl.Detail, request);

            return res;
        }

        /// <summary>
        /// 发票详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<GetInvoiceResponse> DetailAsync(GetInvoiceRequest request)
        {
            var res = _client.PostAsync<GetInvoiceRequest, GetInvoiceResponse>(APIUrl.Detail, request);

            return res;
        }
        #endregion

        #region 发票配置

        public Task<GetInvoiceSetResponse> GetInvoiceSetAsync(GetInvoiceSetRequest request)
        {
            var res = _client.PostAsync<GetInvoiceSetRequest, GetInvoiceSetResponse>(APIUrl.InvoiceSet, request);

            return res;
        }
        #endregion


        #region 获取推荐的空车位列表
        /// <summary>
        /// 获取推荐的空车位列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetCarPlaceListResponse GetCarPlaceList(GetCarPlaceListRequest request)
        {
            var res = _client.Post<GetCarPlaceListRequest, GetCarPlaceListResponse>(APIUrl.GetCarPlaceList, request);

            return res;
        }

        /// <summary>
        /// 获取推荐的空车位列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<GetCarPlaceListResponse> GetCarPlaceListAsync(GetCarPlaceListRequest request)
        {
            var res = _client.PostAsync<GetCarPlaceListRequest, GetCarPlaceListResponse>(APIUrl.GetCarPlaceList, request);

            return res;
        }
        #endregion

        #region 预定车位
        /// <summary>
        /// 预定车位
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public BookCarPlaceResponse BookCarPlace(BookCarPlaceRequest request)
        {
            var res = _client.Post<BookCarPlaceRequest, BookCarPlaceResponse>(APIUrl.BookCarPlace, request);

            return res;
        }

        /// <summary>
        /// 预定车位
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<BookCarPlaceResponse> BookCarPlaceAsync(BookCarPlaceRequest request)
        {
            var res = _client.PostAsync<BookCarPlaceRequest, BookCarPlaceResponse>(APIUrl.BookCarPlace, request);

            return res;
        }
        #endregion

        /// <summary>
        /// 预定车位(天河城定制)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetCarPlaceResponse GetCarPlaceListV2(GetCarPlaceListRequest request)
        {
            var res = _client.Post<GetCarPlaceListRequest, GetCarPlaceResponse>(APIUrl.GetCarPlaceListV2, request);

            return res;
        }

        /// <summary>
        /// 预定车位(天河城定制)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<GetCarPlaceResponse> GetCarPlaceListV2Async(GetCarPlaceListRequest request)
        {
            var res = _client.PostAsync<GetCarPlaceListRequest, GetCarPlaceResponse>(APIUrl.GetCarPlaceListV2, request);

            return res;
        }

        #region 支付宝中车牌换取

        /// <summary>
        /// 支付宝车牌换取
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public PlateNoQueryResponse PlateNoQuery(PlateNoQueryRequest request)
        {
            var res = _client.Post<PlateNoQueryRequest, PlateNoQueryResponse>(APIUrl.PlateNoQuery, request);

            return res;
        }

        /// <summary>
        /// 支付宝车牌换取
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<PlateNoQueryResponse> PlateNoQueryAsync(PlateNoQueryRequest request)
        {
            var res = _client.PostAsync<PlateNoQueryRequest, PlateNoQueryResponse>(APIUrl.PlateNoQuery, request);

            return res;
        }

        #endregion

        #region 支付宝中停车券获取

        /// <summary>
        /// 支付宝中停车券获取
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetParkCouponResponse GetParkCouponInAlipay(GetParkCouponRequest request)
        {
            var res = _client.Post<GetParkCouponRequest, GetParkCouponResponse>(APIUrl.GetParkCouponInAlipay, request);

            return res;
        }

        /// <summary>
        /// 支付宝中停车券获取
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<GetParkCouponResponse> GetParkCouponInAlipayAsync(GetParkCouponRequest request)
        {
            var res = _client.PostAsync<GetParkCouponRequest, GetParkCouponResponse>(APIUrl.GetParkCouponInAlipay, request);

            return res;
        }

        #endregion

        #region 支付宝中查询停车费

        /// <summary>
        /// 支付宝中查询停车费
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetParkFeeResponse GetParkFeeInAlipay(GetParkFeeRequest request)
        {
            var res = _client.Post<GetParkFeeRequest, GetParkFeeResponse>(APIUrl.GetParkFeeInAlipay, request);

            return res;
        }

        /// <summary>
        /// 支付宝中查询停车费
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<GetParkFeeResponse> GetParkFeeInAlipayAsync(GetParkFeeRequest request)
        {
            var res = _client.PostAsync<GetParkFeeRequest, GetParkFeeResponse>(APIUrl.GetParkFeeInAlipay, request);

            return res;
        }

        #endregion

        #region 获取绑定车牌集合（商场，用户下）
        /// <summary>
        /// 获取绑定车牌集合（商场，用户下）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetBindCarResponse GetBindCarList(GetBindCarRequest request)
        {
            var res = _client.Post<GetBindCarRequest, GetBindCarResponse>(APIUrl.GetBindCarList, request);

            return res;
        }

        /// <summary>
        /// 获取绑定车牌集合（商场，用户下）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<GetBindCarResponse> GetBindCarListAsync(GetBindCarRequest request)
        {
            var res = _client.PostAsync<GetBindCarRequest, GetBindCarResponse>(APIUrl.GetBindCarList, request);

            return res;
        }
        #endregion

        #region 获取用户选择的权益（线下）
        /// <summary>
        /// 获取用户选择的权益（线下）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetUserAuthInfoResponse GetUserDeductionTypes(GetUserAuthInfoRequest request)
        {
            var res = _client.Post<GetUserAuthInfoRequest, GetUserAuthInfoResponse>(APIUrl.GetUserDeductionTypes, request);

            return res;
        }

        /// <summary>
        /// 获取用户选择的权益（线下）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<GetUserAuthInfoResponse> GetUserDeductionTypesAsync(GetUserAuthInfoRequest request)
        {
            var res = _client.PostAsync<GetUserAuthInfoRequest, GetUserAuthInfoResponse>(APIUrl.GetUserDeductionTypes, request);

            return res;
        }
        #endregion

        #region 获取车场配置的权益（线下）
        /// <summary>
        ///获取车场配置的权益（线下）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public OfflineDeductionTypesResponse GetOfflineDeductionTypes(OfflineDeductionTypesRequest request)
        {
            var res = _client.Post<OfflineDeductionTypesRequest, OfflineDeductionTypesResponse>(APIUrl.GetOfflineDeductionTypes, request);

            return res;
        }

        /// <summary>
        /// 获取车场配置的权益（线下）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<OfflineDeductionTypesResponse> GetOfflineDeductionTypesAsync(OfflineDeductionTypesRequest request)
        {
            var res = _client.PostAsync<OfflineDeductionTypesRequest, OfflineDeductionTypesResponse>(APIUrl.GetOfflineDeductionTypes, request);

            return res;
        }

        /// <summary>
        /// 获取车场配置的权益（线下）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<OfflineDeductionTypesResponse> GetOfflineOrderRecordAsync(OfflineDeductionTypesRequest request)
        {
            var res = _client.PostAsync<OfflineDeductionTypesRequest, OfflineDeductionTypesResponse>(APIUrl.GetOfflineOrderRecord, request);

            return res;
        }

        /// <summary>
        /// 获取车场配置的权益（线下）优惠2.0
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<OfflineDeductionTypesResponse> GetOfflineOrderRecordV3Async(OfflineDeductionTypesRequest request)
        {
            var res = _client.PostAsync<OfflineDeductionTypesRequest, OfflineDeductionTypesResponse>(APIUrl.GetOfflineOrderRecordV3, request);

            return res;
        }

        /// <summary>
        /// 获取车场配置的权益（线下）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<OfflineDeductionTypesResponse> GetOfflineDeductionTypesByMallIDAsync(OfflineDeductionTypesRequest request)
        {
            var res = _client.PostAsync<OfflineDeductionTypesRequest, OfflineDeductionTypesResponse>(APIUrl.GetOfflineDeductionTypesByMallID, request);

            return res;
        }




        #endregion

        #region 获取绑定相关配置
        /// <summary>
        ///获取绑定相关配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetBindCarSettingResponse GetBindCarSetting(GetBindCarSettingRequest request)
        {
            var res = _client.Post<GetBindCarSettingRequest, GetBindCarSettingResponse>(APIUrl.GetBindCarSetting, request);

            return res;
        }

        /// <summary>
        /// 获取绑定相关配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<GetBindCarSettingResponse> GetBindCarSettingAsync(GetBindCarSettingRequest request)
        {
            var res = _client.PostAsync<GetBindCarSettingRequest, GetBindCarSettingResponse>(APIUrl.GetBindCarSetting, request);

            return res;
        }
        #endregion

        #region 获取车场高级配置
        /// <summary>
        ///获取车场高级配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ParkAuthConfigResponse GetParkAuthConfig(ParkAuthConfigRequest request)
        {
            var res = _client.Post<ParkAuthConfigRequest, ParkAuthConfigResponse>(APIUrl.GetParkAuthConfig, request);

            return res;
        }

        /// <summary>
        /// 获取车场高级配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<ParkAuthConfigResponse> GetParkAuthConfigAsync(ParkAuthConfigRequest request)
        {
            var res = _client.PostAsync<ParkAuthConfigRequest, ParkAuthConfigResponse>(APIUrl.GetParkAuthConfig, request);

            return res;
        }

        /// <summary>
        /// 获取商场高级配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<ParkAuthConfigResponse> GetAuthConfigAsync(ParkAuthConfigRequest request)
        {
            var res = _client.PostAsync<ParkAuthConfigRequest, ParkAuthConfigResponse>(APIUrl.GetAuthConfig, request);

            return res;
        }
        #endregion

        #region 获取车辆支付宝代扣状态
        /// <summary>
        ///获取车辆支付宝代扣状态
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public AgreementQueryResponse GetAgreementQuery(AgreementQueryRequest request)
        {
            var res = _client.Post<AgreementQueryRequest, AgreementQueryResponse>(APIUrl.GetAgreementQuery, request);

            return res;
        }

        /// <summary>
        /// 获取车辆支付宝代扣状态
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<AgreementQueryResponse> GetAgreementQueryAsync(AgreementQueryRequest request)
        {
            var res = _client.PostAsync<AgreementQueryRequest, AgreementQueryResponse>(APIUrl.GetAgreementQuery, request);

            return res;
        }
        #endregion

        #region 获取绑车管理信息
        /// <summary>
        ///获取绑车管理信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public BindCarManageInfoResponse GetBindCarManageInfo(BindCarManageInfoRequest request)
        {
            var res = _client.Post<BindCarManageInfoRequest, BindCarManageInfoResponse>(APIUrl.GetBindCarManageInfo, request);

            return res;
        }

        /// <summary>
        /// 获取绑车管理信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<BindCarManageInfoResponse> GetBindCarManageInfoAsync(BindCarManageInfoRequest request)
        {
            var res = _client.PostAsync<BindCarManageInfoRequest, BindCarManageInfoResponse>(APIUrl.GetBindCarManageInfo, request);

            return res;
        }
        #endregion

        #region 获取版本号
        /// <summary>
        /// 获取版本号
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetVerSionResponse GetVerSionNumber(GetVerSionRequest request)
        {
            var res = _client.Post<GetVerSionRequest, GetVerSionResponse>(APIUrl.GetVerSionNumber, request);

            return res;
        }

        /// <summary>
        /// 获取版本号
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<GetVerSionResponse> GetVerSionNumberAsync(GetVerSionRequest request)
        {
            var res = _client.PostAsync<GetVerSionRequest, GetVerSionResponse>(APIUrl.GetVerSionNumber, request);

            return res;
        }
        #endregion

        #region 获取车场首页车辆
        /// <summary>
        /// 获取车场首页车辆
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetCarListResponse GetCarList(GetCarListRequest request)
        {
            var res = _client.Post<GetCarListRequest, GetCarListResponse>(APIUrl.GetCarList, request);

            return res;
        }

        /// <summary>
        /// 获取车场首页车辆
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<GetCarListResponse> GetCarListAsync(GetCarListRequest request)
        {
            var res = _client.PostAsync<GetCarListRequest, GetCarListResponse>(APIUrl.GetCarList, request);

            return res;
        }

        #endregion

        #region 获取费用快照 by wulefu 2018-02-05
        /// <summary>
        /// 获取费用快照
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetParkFeeResponse GetParkFeeSnapShotLimited(GetParkOrderRequest request)
        {
            var res = _client.Post<GetParkOrderRequest, GetParkFeeResponse>(APIUrl.GetParkFeeSnapShotLimited, request);

            return res;
        }

        /// <summary>
        /// 获取费用快照
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<GetParkFeeResponse> GetParkFeeSnapShotLimitedAsync(GetParkOrderRequest request)
        {
            var res = _client.PostAsync<GetParkOrderRequest, GetParkFeeResponse>(APIUrl.GetParkFeeSnapShotLimited, request);

            return res;
        }
        #endregion

        #region 获取停车费信息 by wulefu 2018-02-05
        /// <summary>
        /// 获取停车费信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetParkFeeResponse GetParkFeeLimited(GetParkFeeRequest request)
        {
            var res = _client.Post<GetParkFeeRequest, GetParkFeeResponse>(APIUrl.GetParkFeeLimited, request);

            return res;
        }

        /// <summary>
        /// 获取停车费信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<GetParkFeeResponse> GetParkFeeLimitedAsync(GetParkFeeRequest request)
        {
            var res = _client.PostAsync<GetParkFeeRequest, GetParkFeeResponse>(APIUrl.GetParkFeeLimited, request);

            return res;
        }
        #endregion
        #region 获取停车券 by wulefu 2018-02-09
        /// <summary>
        /// 获取停车券
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetParkCouponResponse GetParkCouponLimited(GetParkCouponRequest request)
        {
            var res = _client.Post<GetParkCouponRequest, GetParkCouponResponse>(APIUrl.GetParkCouponLimited, request);

            return res;
        }

        /// <summary>
        /// 获取停车券
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<GetParkCouponResponse> GetParkCouponLimitedAsync(GetParkCouponRequest request)
        {
            var res = _client.PostAsync<GetParkCouponRequest, GetParkCouponResponse>(APIUrl.GetParkCouponLimited, request);

            return res;
        }
        #endregion

        #region 成都万象城 add by wulefu 2018-02-26
        /// <summary>
        /// 获取停车券
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetTicketResponse AddTicket(AddTicketRequest request)
        {
            var res = _client.Post<AddTicketRequest, GetTicketResponse>(APIUrl.AddTicket, request);

            return res;
        }

        /// <summary>
        /// 获取停车券
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<GetTicketResponse> AddTicketAsync(AddTicketRequest request)
        {
            var res = _client.PostAsync<AddTicketRequest, GetTicketResponse>(APIUrl.AddTicket, request);

            return res;
        }

        /// <summary>
        /// 支付停车费
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public PayParkFeeResponse PayParkFeeHuaRun(PayParkFeeRequest request)
        {
            var res = _client.Post<PayParkFeeRequest, PayParkFeeResponse>(APIUrl.PayParkFeeHuaRun, request);

            return res;
        }

        /// <summary>
        /// 支付停车费
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<PayParkFeeResponse> PayParkFeeHuaRunAsync(PayParkFeeRequest request)
        {
            var res = _client.PostAsync<PayParkFeeRequest, PayParkFeeResponse>(APIUrl.PayParkFeeHuaRun, request);

            return res;
        }
        #endregion

        #region 入场通知
        /// <summary>
        /// 入场通知
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Service.Open.ContractModel.ResponseModel EnterInfoNotify(Mc.Park.Service.Open.ContractModel.EnterOrExitOpenRequest request)
        {
            var res = _client.Post<Mc.Park.Service.Open.ContractModel.EnterOrExitOpenRequest, Service.Open.ContractModel.ResponseModel>(APIUrl.EnterInfoNotify, request);

            return res;
        }

        /// <summary>
        /// 入场通知
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<Service.Open.ContractModel.ResponseModel> EnterInfoNotifyAsync(Mc.Park.Service.Open.ContractModel.EnterOrExitOpenRequest request)
        {
            var res = _client.PostAsync<Mc.Park.Service.Open.ContractModel.EnterOrExitOpenRequest, Service.Open.ContractModel.ResponseModel>(APIUrl.EnterInfoNotify, request);

            return res;
        }
        #endregion

        #region 出场通知
        /// <summary>
        /// 出场通知
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Service.Open.ContractModel.ResponseModel ExitInfoNotify(Mc.Park.Service.Open.ContractModel.EnterOrExitOpenRequest request)
        {
            var res = _client.Post<Mc.Park.Service.Open.ContractModel.EnterOrExitOpenRequest, Service.Open.ContractModel.ResponseModel>(APIUrl.ExitInfoNotify, request);

            return res;
        }

        /// <summary>
        /// 出场通知
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<Service.Open.ContractModel.ResponseModel> ExitInfoNotifyAsync(Mc.Park.Service.Open.ContractModel.EnterOrExitOpenRequest request)
        {
            var res = _client.PostAsync<Mc.Park.Service.Open.ContractModel.EnterOrExitOpenRequest, Service.Open.ContractModel.ResponseModel>(APIUrl.ExitInfoNotify, request);

            return res;
        }
        #endregion

        #region 缴费代扣
        /// <summary>
        /// 缴费代扣
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Mc.Park.Service.Open.ContractModel.PayOrderOpenResponse PayOrder(Mc.Park.Service.Open.ContractModel.PayOrderOpenRequest request)
        {
            var res = _client.Post<Mc.Park.Service.Open.ContractModel.PayOrderOpenRequest, Mc.Park.Service.Open.ContractModel.PayOrderOpenResponse>(APIUrl.PayOrder, request);

            return res;
        }

        /// <summary>
        /// 缴费代扣
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<Mc.Park.Service.Open.ContractModel.PayOrderOpenResponse> PayOrderAsync(Mc.Park.Service.Open.ContractModel.PayOrderOpenRequest request)
        {
            var res = _client.PostAsync<Mc.Park.Service.Open.ContractModel.PayOrderOpenRequest, Mc.Park.Service.Open.ContractModel.PayOrderOpenResponse>(APIUrl.PayOrder, request);

            return res;
        }
        #endregion


        #region 获取停车费信息 龙湖
        /// <summary>
        /// 获取停车费信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetParkFeeResponse GetParkFeeLongFor(GetParkFeeRequest request)
        {
            var res = _client.Post<GetParkFeeRequest, GetParkFeeResponse>(APIUrl.GetParkFeeLongFor, request);

            return res;
        }

        /// <summary>
        /// 获取停车费信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<GetParkFeeResponse> GetParkFeeLongForAsync(GetParkFeeRequest request)
        {
            var res = _client.PostAsync<GetParkFeeRequest, GetParkFeeResponse>(APIUrl.GetParkFeeLongFor, request);

            return res;
        }
        #endregion

        #region 获取停车费信息 越秀国金中心
        /// <summary>
        /// 获取停车费信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetParkFeeResponse GetParkFeeIFC(GetParkFeeRequest request)
        {
            var res = _client.Post<GetParkFeeRequest, GetParkFeeResponse>(APIUrl.GetParkFeeIFC, request);

            return res;
        }

        /// <summary>
        /// 获取停车费信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<GetParkFeeResponse> GetParkFeeIFCAsync(GetParkFeeRequest request)
        {
            var res = _client.PostAsync<GetParkFeeRequest, GetParkFeeResponse>(APIUrl.GetParkFeeIFC, request);

            return res;
        }
        #endregion

        #region 绑定车牌

        public BindCarResponse BindCar(BindCarRequest request)
        {
            var res = _client.Post<BindCarRequest, BindCarResponse>(APIUrl.BindCar, request);

            return res;
        }

        public Task<BindCarResponse> BindCarAsync(BindCarRequest request)
        {
            var res = _client.PostAsync<BindCarRequest, BindCarResponse>(APIUrl.BindCar, request);

            return res;
        }

        #endregion

        #region 删除绑定车牌

        public UnBindCarResponse UnBindCar(UnBindCarRequest request)
        {
            var res = _client.Post<UnBindCarRequest, UnBindCarResponse>(APIUrl.UnBindCar, request);

            return res;
        }

        public Task<UnBindCarResponse> UnBindCarAsync(UnBindCarRequest request)
        {
            var res = _client.PostAsync<UnBindCarRequest, UnBindCarResponse>(APIUrl.UnBindCar, request);

            return res;
        }

        #endregion


        /// <summary>
        /// 招行回调函数
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<string> GetCMBNetPayment_CallBack(GetCMBNetPaymentCallBackRequest request)
        {
            var res = _client.PostAsync<GetCMBNetPaymentCallBackRequest, string>(APIUrl.GetCMBNetPayment_CallBack, request);

            return res;
        }

        /// <summary>
        /// 招行回调内容
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<string> GetCMBCallBack(GetCMBNetPaymentCallBackRequest request)
        {
            var res = _client.PostAsync<GetCMBNetPaymentCallBackRequest, string>(APIUrl.GetCMBCallBack, request);

            return res;
        }

        /// <summary>
        /// 招行取消回调函数
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<string> GetCMBCancel_CallBack(GetCMBNetPaymentCallBackRequest request)
        {
            var res = _client.PostAsync<GetCMBNetPaymentCallBackRequest, string>(APIUrl.GetCMBCancel_CallBack, request);

            return res;
        }

        public Task<string> GetJDPayNetPayment_CallBack(GetJDPayNetPaymentCallBackRequest request)
        {
            var res = _client.PostAsync<GetJDPayNetPaymentCallBackRequest, string>(APIUrl.GetJDNetPayment_CallBack, request);

            return res;
        }

        #region

        /// <summary>
        /// 获取ParkID
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<GetParkIDResponse> GetParkIDAsync(GetParkIDRequest request)
        {
            var res = _client.PostAsync<GetParkIDRequest, GetParkIDResponse>(APIUrl.GetParkID, request);

            return res;
        }
        #endregion


        #region 为定制中心提供的接口
        public GetUserInfoByPlateNoResponse GetUserInfoByPlateNo(GetUserInfoByPlateNoRequest request)
        {
            var res = _client.Post<GetUserInfoByPlateNoRequest, GetUserInfoByPlateNoResponse>(APIUrl.GetUserInfoByPlateNo, request);

            return res;
        }

        public Task<GetUserInfoByPlateNoResponse> GetUserInfoByPlateNoAsync(GetUserInfoByPlateNoRequest request)
        {
            var res = _client.PostAsync<GetUserInfoByPlateNoRequest, GetUserInfoByPlateNoResponse>(APIUrl.GetUserInfoByPlateNo, request);

            return res;
        }

        #endregion

        #region 获取微信支付分
        /// <summary>
        ///获取车场高级配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<string> GetWXPayPointPathAsync(ParkAuthConfigRequest request)
        {
            var res = _client.PostAsync<ParkAuthConfigRequest, string>(APIUrl.GetWXPayPointPath, request);

            return res;
        }

        #endregion
    }
}
