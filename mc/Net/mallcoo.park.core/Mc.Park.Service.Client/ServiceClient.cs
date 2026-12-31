using Mc.Park.Service.ContractModel;
using Raven.Rpc.HttpProtocol;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service.Client
{
    public partial class ServiceClient
    {
        private static ServiceClient _instance = null;
        private RpcHttpClient _client;
        private Func<string> tokenFunc;

        /// <summary>
        /// 获取实例
        /// </summary>
        public static ServiceClient GetInstance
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
        private ServiceClient(RpcHttpClient client)
        {
            _client = client;
            _client.RequestContentDataHandler += ServiceClient_RequestContentDataHandler;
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
            ;
        }

        private void ServiceClient_RequestContentDataHandler(ref object data)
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
            _instance = new ServiceClient(client);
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
            var res = _client.Post<GetParkListRequest, GetParkListResponse>(ServiceUrl.ParkList, request);

            return res;
        }

        /// <summary>
        /// 获取停车场列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<GetParkListResponse> GetParkListAsync(GetParkListRequest request)
        {
            var res = _client.PostAsync<GetParkListRequest, GetParkListResponse>(ServiceUrl.ParkList, request);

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
            var res = _client.Post<GetParkRequest, GetParkResponse>(ServiceUrl.ParkDetail, request);

            return res;
        }

        /// <summary>
        /// 获取停车场列详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<GetParkResponse> GetParkDetailAsync(GetParkRequest request)
        {
            var res = _client.PostAsync<GetParkRequest, GetParkResponse>(ServiceUrl.ParkDetail, request);

            return res;
        }

        #endregion

        #region 寻车
        /// <summary>
        /// 寻车
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public CarLocationResponse FindCar(CarLocationRequest request)
        {
            var res = _client.Post<CarLocationRequest, CarLocationResponse>(ServiceUrl.FindCar, request);

            return res;
        }

        /// <summary>
        /// 寻车
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<CarLocationResponse> FindCarAsync(CarLocationRequest request)
        {
            var res = _client.PostAsync<CarLocationRequest, CarLocationResponse>(ServiceUrl.FindCar, request);

            return res;
        }
        #endregion

        #region 获取车场空余车位数
        /// <summary>
        /// 获取车场空余车位数
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetFreeSpaceNumResponse GetFreeSpaceNum(GetFreeSpaceNumRequest request)
        {
            var res = _client.Post<GetFreeSpaceNumRequest, GetFreeSpaceNumResponse>(ServiceUrl.GetFreeSpaceNum, request);

            return res;
        }

        /// <summary>
        /// 获取车场空余车位数
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<GetFreeSpaceNumResponse> GetFreeSpaceNumAsync(GetFreeSpaceNumRequest request)
        {
            var res = _client.PostAsync<GetFreeSpaceNumRequest, GetFreeSpaceNumResponse>(ServiceUrl.GetFreeSpaceNum, request);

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
            var res = _client.Post<GetParkFeeRequest, GetParkFeeResponse>(ServiceUrl.GetParkFee, request);

            return res;
        }

        /// <summary>
        /// 获取停车费信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<GetParkFeeResponse> GetParkFeeAsync(GetParkFeeRequest request)
        {
            var res = _client.PostAsync<GetParkFeeRequest, GetParkFeeResponse>(ServiceUrl.GetParkFee, request);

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
            var res = _client.Post<SetParkFeeRequest, SetParkFeeResponse>(ServiceUrl.SetParkFee, request);

            return res;
        }

        /// <summary>
        /// 生成线下停车费订单
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<SetParkFeeResponse> SetParkFeeAsync(SetParkFeeRequest request)
        {
            var res = _client.PostAsync<SetParkFeeRequest, SetParkFeeResponse>(ServiceUrl.SetParkFee, request);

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
            var res = _client.Post<GetParkOrderRequest, GetParkOrderResponse>(ServiceUrl.PayParkFee, request);

            return res;
        }

        /// <summary>
        /// 支付停车费
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<GetParkOrderResponse> PayParkFeeAsync(GetParkOrderRequest request)
        {
            var res = _client.PostAsync<GetParkOrderRequest, GetParkOrderResponse>(ServiceUrl.PayParkFee, request);

            return res;
        }
        #endregion

        #region 支付停车费回调
        /// <summary>
        /// 支付停车费回调
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetPayParkFeeResponse PayParkFeeNotify(GetPayParkFeeRequest request)
        {
            var res = _client.Post<GetPayParkFeeRequest, GetPayParkFeeResponse>(ServiceUrl.PayParkFeeNotify, request);

            return res;
        }

        /// <summary>
        /// 支付停车费回调
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<GetPayParkFeeResponse> PayParkFeeNotifyAsync(GetPayParkFeeRequest request)
        {
            var res = _client.PostAsync<GetPayParkFeeRequest, GetPayParkFeeResponse>(ServiceUrl.PayParkFeeNotify, request);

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
            var res = _client.Post<GetParkOrderListRequest, GetParkOrderListResponse>(ServiceUrl.OrderList, request);

            return res;
        }

        /// <summary>
        /// 获取支付订单列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<GetParkOrderListResponse> GetParkOrderListAsync(GetParkOrderListRequest request)
        {
            var res = _client.PostAsync<GetParkOrderListRequest, GetParkOrderListResponse>(ServiceUrl.OrderList, request);

            return res;
        }

        /// <summary>
        /// 获取订单列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<GetParkOrderListResponse> GetUserOrderListAsync(GetParkOrderListRequest request)
        {
            var res = _client.PostAsync<GetParkOrderListRequest, GetParkOrderListResponse>(ServiceUrl.OrderGetList, request);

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
            var res = _client.Post<GetParkOrderDetailRequest, GetParkOrderDetailResponse>(ServiceUrl.OrderDetail, request);

            return res;
        }

        /// <summary>
        /// 获取支付订单详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<GetParkOrderDetailResponse> GetParkOrderDetailAsync(GetParkOrderDetailRequest request)
        {
            var res = _client.PostAsync<GetParkOrderDetailRequest, GetParkOrderDetailResponse>(ServiceUrl.OrderDetail, request);

            return res;
        }

        /// <summary>
        /// 获取支付订单详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<GetParkOrderDetailResponse> GetUserOrderDetailAsync(GetParkOrderDetailRequest request)
        {
            var res = _client.PostAsync<GetParkOrderDetailRequest, GetParkOrderDetailResponse>(ServiceUrl.OrderGetDetail, request);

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
            var res = _client.Post<GetParkCouponRequest, GetParkCouponResponse>(ServiceUrl.GetParkCoupon, request);

            return res;
        }

        /// <summary>
        /// 获取停车券
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<GetParkCouponResponse> GetParkCouponAsync(GetParkCouponRequest request)
        {
            var res = _client.PostAsync<GetParkCouponRequest, GetParkCouponResponse>(ServiceUrl.GetParkCoupon, request);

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
            var res = _client.Post<CommonPlateListRequest, CommonPlateListResponse>(ServiceUrl.GetPlateList, request);

            return res;
        }

        /// <summary>
        /// 获取常用车牌
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<CommonPlateListResponse> GetCommonPlateListAsync(CommonPlateListRequest request)
        {
            var res = _client.PostAsync<CommonPlateListRequest, CommonPlateListResponse>(ServiceUrl.GetPlateList, request);

            return res;
        }
        #endregion

        #region 根据车牌获取车场用户
        /// <summary>
        /// 根据车牌获取车场用户
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetParkUserResponse GetParkUserByPlateNo(GetParkUserRequest request)
        {
            var res = _client.Post<GetParkUserRequest, GetParkUserResponse>(ServiceUrl.GetParkUserByPlateNo, request);

            return res;
        }

        /// <summary>
        /// 根据车牌获取车场用户
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<GetParkUserResponse> GetParkUserByPlateNoAsync(GetParkUserRequest request)
        {
            var res = _client.PostAsync<GetParkUserRequest, GetParkUserResponse>(ServiceUrl.GetParkUserByPlateNo, request);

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
            var res = _client.Post<CommonPlateListRequest, CommonPlateListResponse>(ServiceUrl.DelPlateList, request);

            return res;
        }

        /// <summary>
        /// 删除常用车牌
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<CommonPlateListResponse> DelCommonPlateListAsync(CommonPlateListRequest request)
        {
            var res = _client.PostAsync<CommonPlateListRequest, CommonPlateListResponse>(ServiceUrl.DelPlateList, request);

            return res;
        }
        #endregion

        #region 设置用户权益（朝大领权益专用）
        /// <summary>
        /// 设置用户权益（朝大领权益专用）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public MemberRightsResponse SetUserRight(MemberRightsRequest request)
        {
            var res = _client.Post<MemberRightsRequest, MemberRightsResponse>(ServiceUrl.SetUserRight, request);

            return res;
        }

        /// <summary>
        /// 设置用户权益（朝大领权益专用）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<MemberRightsResponse> SetUserRightAsync(MemberRightsRequest request)
        {
            var res = _client.PostAsync<MemberRightsRequest, MemberRightsResponse>(ServiceUrl.SetUserRight, request);

            return res;
        }
        #endregion

        #region 获取用户权益 （朝大领权益专用）
        /// <summary>
        /// 获取用户权益（朝大领权益专用）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public MemberRightsResponse GetUserRight(MemberRightsRequest request)
        {
            var res = _client.Post<MemberRightsRequest, MemberRightsResponse>(ServiceUrl.GetUserRight, request);

            return res;
        }

        /// <summary>
        /// 获取用户权益（朝大领权益专用）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<MemberRightsResponse> GetUserRightAsync(MemberRightsRequest request)
        {
            var res = _client.PostAsync<MemberRightsRequest, MemberRightsResponse>(ServiceUrl.GetUserRight, request);

            return res;
        }
        #endregion

        #region 获取会员权益
        /// <summary>
        /// 获取会员权益
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetMemberRightResponse GetMemberRight(GetMemberRightRequest request)
        {
            var res = _client.Post<GetMemberRightRequest, GetMemberRightResponse>(ServiceUrl.GetMemberRight, request);

            return res;
        }

        /// <summary>
        /// 获取会员权益
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<GetMemberRightResponse> GetMemberRightAsync(MemberRightsRequest request)
        {
            var res = _client.PostAsync<MemberRightsRequest, GetMemberRightResponse>(ServiceUrl.GetMemberRight, request);

            return res;
        }
        #endregion

        #region 使用会员权益
        /// <summary>
        /// 使用会员权益
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public UseMemberRightResponse UseMemberRight(UseMemberRightRequest request)
        {
            var res = _client.Post<UseMemberRightRequest, UseMemberRightResponse>(ServiceUrl.UseMemberRight, request);

            return res;
        }

        /// <summary>
        /// 使用会员权益
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<UseMemberRightResponse> UseMemberRightAsync(UseMemberRightRequest request)
        {
            var res = _client.PostAsync<UseMemberRightRequest, UseMemberRightResponse>(ServiceUrl.UseMemberRight, request);

            return res;
        }
        #endregion

        #region 抵扣回滚
        /// <summary>
        /// 抵扣回滚
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel ParkDeduPreRollBack(RefundRequest request)
        {
            var res = _client.Post<RefundRequest, ResponseModel>(ServiceUrl.ParkDeduPreRollBack, request);

            return res;
        }

        /// <summary>
        /// 抵扣回滚
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<ResponseModel> ParkDeduPreRollBackAsync(RefundRequest request)
        {
            var res = _client.PostAsync<RefundRequest, ResponseModel>(ServiceUrl.ParkDeduPreRollBack, request);

            return res;
        }
        #endregion

        #region 获取停车费信息 （服务台）
        /// <summary>
        /// 获取停车费信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetParkFeeResponse GetParkFeeBackStage(GetParkFeeRequest request)
        {
            var res = _client.Post<GetParkFeeRequest, GetParkFeeResponse>(ServiceUrl.GetParkFeeBackStage, request);

            return res;
        }

        /// <summary>
        /// 获取停车费信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<GetParkFeeResponse> GetParkFeeBackStageAsync(GetParkFeeRequest request)
        {
            var res = _client.PostAsync<GetParkFeeRequest, GetParkFeeResponse>(ServiceUrl.GetParkFeeBackStage, request);

            return res;
        }
        #endregion

        #region 支付停车费  （服务台）
        /// <summary>
        /// 支付停车费
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetParkOrderResponse PayParkFeeBackStage(GetParkOrderRequest request)
        {
            var res = _client.Post<GetParkOrderRequest, GetParkOrderResponse>(ServiceUrl.PayParkFeeBackStage, request);

            return res;
        }

        /// <summary>
        /// 支付停车费
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<GetParkOrderResponse> PayParkFeeBackStageAsync(GetParkOrderRequest request)
        {
            var res = _client.PostAsync<GetParkOrderRequest, GetParkOrderResponse>(ServiceUrl.PayParkFeeBackStage, request);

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
            var res = _client.Post<GetInvoiceRequest, GetInvoiceResponse>(ServiceUrl.Apply, request);

            return res;
        }

        /// <summary>
        /// 发票申领
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<GetInvoiceResponse> ApplyAsync(GetInvoiceRequest request)
        {
            var res = _client.PostAsync<GetInvoiceRequest, GetInvoiceResponse>(ServiceUrl.Apply, request);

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
            var res = _client.Post<GetInvoiceListRequest, GetInvoiceListResponse>(ServiceUrl.List, request);

            return res;
        }

        /// <summary>
        /// 发票列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<GetInvoiceListResponse> ListAsync(GetInvoiceListRequest request)
        {
            var res = _client.PostAsync<GetInvoiceListRequest, GetInvoiceListResponse>(ServiceUrl.List, request);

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
            var res = _client.Post<GetInvoiceRequest, GetInvoiceResponse>(ServiceUrl.Detail, request);

            return res;
        }

        /// <summary>
        /// 发票详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<GetInvoiceResponse> DetailAsync(GetInvoiceRequest request)
        {
            var res = _client.PostAsync<GetInvoiceRequest, GetInvoiceResponse>(ServiceUrl.Detail, request);

            return res;
        }
        #endregion

        #region 订单同步至支付宝
        /// <summary>
        /// 订单同步至支付宝
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ParkFeeOrderSyncResponse OrderSync(ParkFeeOrderSyncRequest request)
        {
            var res = _client.Post<ParkFeeOrderSyncRequest, ParkFeeOrderSyncResponse>(ServiceUrl.OrderSync, request);

            return res;
        }

        /// <summary>
        /// 订单同步至支付宝
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<ParkFeeOrderSyncResponse> OrderSyncsync(ParkFeeOrderSyncRequest request)
        {
            var res = _client.PostAsync<ParkFeeOrderSyncRequest, ParkFeeOrderSyncResponse>(ServiceUrl.OrderSync, request);

            return res;
        }
        #endregion

        #region 查询支付中心订单,进行信息补全
        public Task<OrderTradeNoResponse> HanldePayOrderAsync(OrderTradeNoRequest request)
        {
            var res = _client.PostAsync<OrderTradeNoRequest, OrderTradeNoResponse>(ServiceUrl.HandlePayOrderSync, request);

            return res;
        }
        #endregion

        #region 根据用户和商场信息查询用户车牌绑定信息
        /// <summary>        
        /// 根据用户和商场信息查询用户车牌绑定信息        
        /// </summary>        
        /// <param name="request"></param>        
        /// <returns></returns>        
        public GetPlateNoByUIDResponse GetPlateNoByUID(GetPlateNoByUIDRequest request)
        {
            var res = _client.Post<GetPlateNoByUIDRequest, GetPlateNoByUIDResponse>(ServiceUrl.GetPlateNoByUID, request);

            return res;
        }

        /// <summary>        
        /// 根据用户和商场信息查询用户车牌绑定信息        
        /// </summary>       
        /// <param name="request"></param>        
        /// <returns></returns>        
        public Task<GetPlateNoByUIDResponse> GetPlateNoByUIDAsync(GetPlateNoByUIDRequest request)
        {
            var res = _client.PostAsync<GetPlateNoByUIDRequest, GetPlateNoByUIDResponse>(ServiceUrl.GetPlateNoByUID, request);

            return res;
        }

        #endregion

        #region 通过商场ID和车牌号进行费用查询
        /// <summary>        
        /// 通过商场ID和车牌号进行费用查询        
        /// </summary>        
        /// <param name="request"></param>       
        /// <returns></returns>        
        public GetParkFeeResponse GetParkFeeV2(GetParkFeeRequest request)
        {
            var res = _client.Post<GetParkFeeRequest, GetParkFeeResponse>(ServiceUrl.GetParkFeeV2, request);

            return res;
        }

        /// <summary>        
        /// 通过商场ID和车牌号进行费用查询        
        /// </summary>        
        /// <param name="request"></param>        
        /// <returns></returns>        
        public Task<GetParkFeeResponse> GetParkFeeV2Async(GetParkFeeRequest request)
        {
            var res = _client.PostAsync<GetParkFeeRequest, GetParkFeeResponse>(ServiceUrl.GetParkFeeV2, request);

            return res;
        }

        #endregion

        #region 车牌订单查询，按车牌查询最近7天的缴费记录，需要提供该订单的全量信息
        /// <summary>        
        /// 车牌订单查询，按车牌查询最近7天的缴费记录，需要提供该订单的全量信息       
        /// </summary>        
        /// <param name="request"></param>        
        /// <returns></returns>        
        public GetParkOrderListLatelyResponse GetOrderList(GetParkOrderListLatelyRequest request)
        {
            var res = _client.Post<GetParkOrderListLatelyRequest, GetParkOrderListLatelyResponse>(ServiceUrl.GetOrderList, request);

            return res;
        }

        /// <summary>
        /// 车牌订单查询，按车牌查询最近7天的缴费记录，需要提供该订单的全量信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>        
        public Task<GetParkOrderListLatelyResponse> GetOrderListAsync(GetParkOrderListLatelyRequest request)
        {
            var res = _client.PostAsync<GetParkOrderListLatelyRequest, GetParkOrderListLatelyResponse>(ServiceUrl.GetOrderList, request);

            return res;
        }

        #endregion

        #region 车牌订单查询，按车牌查询一段时间内的缴费记录，需要提供该订单的全量信息
        /// <summary>        
        /// 车牌订单查询，按车牌查询一段时间内的缴费记录，需要提供该订单的全量信息       
        /// </summary>        
        /// <param name="request"></param>        
        /// <returns></returns>        
        public GetParkOrderListLatelyResponse GetOrderListByTime(GetParkOrderListLatelyRequest request)
        {
            var res = _client.Post<GetParkOrderListLatelyRequest, GetParkOrderListLatelyResponse>(ServiceUrl.GetOrderListByTime, request);

            return res;
        }

        /// <summary>
        /// 车牌订单查询，按车牌查询最近7天的缴费记录，需要提供该订单的全量信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>        
        public Task<GetParkOrderListLatelyResponse> GetOrderListByTimeAsync(GetParkOrderListLatelyRequest request)
        {
            var res = _client.PostAsync<GetParkOrderListLatelyRequest, GetParkOrderListLatelyResponse>(ServiceUrl.GetOrderListByTime, request);

            return res;
        }

        #endregion

        #region 日志查询接口，针对某笔订单查询缴费日志
        /// <summary>        
        /// 日志查询接口，针对某笔订单查询缴费日志        
        /// </summary>        
        /// <param name="request"></param>        
        /// <returns></returns>        
        public OrderLogResponse GetOrderLogList(OrderLogRequest request)
        {
            var res = _client.Post<OrderLogRequest, OrderLogResponse>(ServiceUrl.GetOrderLogList, request);

            return res;
        }

        /// <summary>        
        /// 日志查询接口，针对某笔订单查询缴费日志        
        /// </summary>        
        /// <param name="request"></param>        
        /// <returns></returns>        
        public Task<OrderLogResponse> GetOrderLogListAsync(OrderLogRequest request)
        {
            var res = _client.PostAsync<OrderLogRequest, OrderLogResponse>(ServiceUrl.GetOrderLogList, request);

            return res;
        }

        #endregion


        #region 获取订单详情
        /// <summary>        
        /// 日志查询接口，针对某笔订单查询缴费日志        
        /// </summary>       
        /// <param name="request"></param>        
        /// <returns></returns>        
        public GetParkOrderDetailLatelResponse GetOrderDetail(GetParkOrderDetailLatelyRequest request)
        {
            var res = _client.Post<GetParkOrderDetailLatelyRequest, GetParkOrderDetailLatelResponse>(ServiceUrl.GetOrderDetail, request);

            return res;
        }

        /// <summary>        
        /// 日志查询接口，针对某笔订单查询缴费日志        
        /// </summary>       
        /// <param name="request"></param>        
        /// <returns></returns>        
        public Task<GetParkOrderDetailLatelResponse> GetOrderDetailAsync(GetParkOrderDetailLatelyRequest request)
        {
            var res = _client.PostAsync<GetParkOrderDetailLatelyRequest, GetParkOrderDetailLatelResponse>(ServiceUrl.GetOrderDetail, request);

            return res;
        }

        #endregion

        #region  车场下载中心


        #region 查看导出列表

        /// <summary>        
        /// 查看导出列表        
        /// </summary>        
        /// <param name="request"></param>       
        /// <returns></returns>        
        public Task<ExportTaskResponse> GetExportTaskListAsync(ExportTaskRequest request)
        {
            var res = _client.PostAsync<ExportTaskRequest, ExportTaskResponse>(ServiceUrl.GetExportTaskList, request);

            return res;
        }

        public Task<ExportAddResponse> ExportAddAsync(ExportAddRequest request)
        {
            var res = _client.PostAsync<ExportAddRequest, ExportAddResponse>(ServiceUrl.ExportAdd, request);

            return res;
        }

        public Task<ExportByIdResponse> ExportByIdAsync(ExportByIdRequest request)
        {
            var res = _client.PostAsync<ExportByIdRequest, ExportByIdResponse>(ServiceUrl.ExportById, request);

            return res;
        }

        #endregion

        #endregion

        #region 优惠管理

        /// <summary>
        /// 立减优惠规则发放
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<GrantReductionResponse> GrantReduction(GrantReductionRequest request)
        {
            var res = _client.PostAsync<GrantReductionRequest, GrantReductionResponse>(ServiceUrl.GrantReduction, request);

            return res;
        }

        #endregion

        #region 绑定和解绑车辆

        /// <summary>
        /// 绑定车牌
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<BindCarResponse> BindCarAsync(BindCarRequest request)
        {
            var res = _client.PostAsync<BindCarRequest, BindCarResponse>(ServiceUrl.BindCar, request);

            return res;
        }

        /// <summary>
        /// 解绑车牌
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<UnBindCarResponse> UnBindCarAsync(UnBindCarRequest request)
        {
            var res = _client.PostAsync<UnBindCarRequest, UnBindCarResponse>(ServiceUrl.UnBindCar, request);

            return res;
        }

        #endregion
    }
}
