using Mc.Park.Service.Open.ContractModel;
using Raven.Rpc.HttpProtocol;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service.Open.Client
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

        #region 根据车牌获取车场用户
        /// <summary>
        /// 根据车牌获取车场用户
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetParkUserOpenResponse GetParkUserByPlateNo(GetParkUserOpenRequest request)
        {
            var res = _client.Post<GetParkUserOpenRequest, GetParkUserOpenResponse>(ServiceUrl.GetParkUserByPlateNo, request);

            return res;
        }

        /// <summary>
        /// 根据车牌获取车场用户
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<GetParkUserOpenResponse> GetParkUserByPlateNoAsync(GetParkUserOpenRequest request)
        {
            var res = _client.PostAsync<GetParkUserOpenRequest, GetParkUserOpenResponse>(ServiceUrl.GetParkUserByPlateNo, request);

            return res;
        }
        #endregion
        
        #region 入场通知
        /// <summary>
        /// 入场通知
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel EnterInfoNotify(EnterOrExitOpenRequest request)
        {
            var res = _client.Post<EnterOrExitOpenRequest, ResponseModel>(ServiceUrl.EnterInfoNotify, request);

            return res;
        }

        /// <summary>
        /// 入场通知
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<ResponseModel> EnterInfoNotifyAsync(EnterOrExitOpenRequest request)
        {
            var res = _client.PostAsync<EnterOrExitOpenRequest, ResponseModel>(ServiceUrl.EnterInfoNotify, request);

            return res;
        }
        #endregion

        #region 寻车
        /// <summary>
        /// 寻车
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public CarLocationOpenResponse GetCarLocToOpen(CarLocationOpenRequest request)
        {
            var res = _client.Post<CarLocationOpenRequest, CarLocationOpenResponse>(ServiceUrl.GetCarLocToOpen, request);

            return res;
        }

        /// <summary>
        /// 寻车
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<CarLocationOpenResponse> GetCarLocToOpenAsync(CarLocationOpenRequest request)
        {
            var res = _client.PostAsync<CarLocationOpenRequest, CarLocationOpenResponse>(ServiceUrl.GetCarLocToOpen, request);

            return res;
        }
        #endregion

        #region 查费
        /// <summary>
        /// 查费
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetParkFeeOpenResponse GetParkFeeToOpen(GetParkFeeOpenRequest request)
        {
            var res = _client.Post<GetParkFeeOpenRequest, GetParkFeeOpenResponse>(ServiceUrl.GetParkFeeToOpen, request);

            return res;
        }

        /// <summary>
        /// 查费
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<GetParkFeeOpenResponse> GetParkFeeToOpenAsync(GetParkFeeOpenRequest request)
        {
            var res = _client.PostAsync<GetParkFeeOpenRequest, GetParkFeeOpenResponse>(ServiceUrl.GetParkFeeToOpen, request);

            return res;
        }
        #endregion

        #region 缴费代扣
        /// <summary>
        /// 缴费代扣
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public PayOrderOpenResponse PayOrder(PayOrderOpenRequest request, int? timeout = null)
        {
            var res = _client.Post<PayOrderOpenRequest, PayOrderOpenResponse>(ServiceUrl.PayOrder, request, timeout: timeout);

            return res;
        }

        /// <summary>
        /// 缴费代扣
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<PayOrderOpenResponse> PayOrderAsync(PayOrderOpenRequest request, int? timeout = null)
        {
            var res = _client.PostAsync<PayOrderOpenRequest, PayOrderOpenResponse>(ServiceUrl.PayOrder, request, timeout: timeout);

            return res;
        }
        #endregion

        #region 出场通知
        /// <summary>
        /// 出场通知
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel ExitInfoNotify(EnterOrExitOpenRequest request)
        {
            var res = _client.Post<EnterOrExitOpenRequest, ResponseModel>(ServiceUrl.ExitInfoNotify, request);

            return res;
        }

        /// <summary>
        /// 出场通知
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<ResponseModel> ExitInfoNotifyAsync(EnterOrExitOpenRequest request)
        {
            var res = _client.PostAsync<EnterOrExitOpenRequest, ResponseModel>(ServiceUrl.ExitInfoNotify, request);

            return res;
        }
        #endregion

        #region 根据车牌获取会员信息
        /// <summary>
        /// 根据车牌获取会员信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetMemberInfoOpenResponse GetMemberInfo(GetMemberInfoOpenRequest request)
        {
            var res = _client.Post<GetMemberInfoOpenRequest,GetMemberInfoOpenResponse>(ServiceUrl.GetMemberInfo, request);

            return res;
        }

        /// <summary>
        /// 根据车牌获取会员信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<GetMemberInfoOpenResponse> GetMemberInfoAsync(GetMemberInfoOpenRequest request)
        {
            var res = _client.PostAsync<GetMemberInfoOpenRequest, GetMemberInfoOpenResponse>(ServiceUrl.GetMemberInfo, request);

            return res;
        }
        #endregion


        #region 根据车牌获取会员信息--仁恒定制
        /// <summary>
        /// 根据车牌获取会员信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetMemberCardNoOpenResponse GetMemberCardNo(GetMemberCardNoOpenRequest request)
        {
            var res = _client.Post<GetMemberCardNoOpenRequest, GetMemberCardNoOpenResponse>(ServiceUrl.GetMemberCardNo, request);

            return res;
        }

        /// <summary>
        /// 根据车牌获取会员信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<GetMemberCardNoOpenResponse> GetMemberCardNoAsync(GetMemberCardNoOpenRequest request)
        {
            var res = _client.PostAsync<GetMemberCardNoOpenRequest, GetMemberCardNoOpenResponse>(ServiceUrl.GetMemberCardNo, request);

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
        public Task<GetMemberRightResponse> GetMemberRightAsync(GetMemberRightRequest request)
        {
            var res = _client.PostAsync<GetMemberRightRequest, GetMemberRightResponse>(ServiceUrl.GetMemberRight, request);

            return res;
        }
        #endregion

        #region 核销会员权益
        /// <summary>
        /// 核销会员权益
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public UseMemberRightResponse UseMemberRight(UseMemberRightRequest request)
        {
            var res = _client.Post<UseMemberRightRequest, UseMemberRightResponse>(ServiceUrl.UseMemberRight, request);

            return res;
        }

        /// <summary>
        /// 核销会员权益
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<UseMemberRightResponse> UseMemberRightAsync(UseMemberRightRequest request)
        {
            var res = _client.PostAsync<UseMemberRightRequest, UseMemberRightResponse>(ServiceUrl.UseMemberRight, request);

            return res;
        }
        #endregion

        ///// <summary>
        ///// 检查用户是否绑定该车牌
        ///// </summary>
        ///// <param name="request"></param>
        ///// <returns></returns>
        //public Task<CheckUserBindCarResponse> CheckUserBindCarAsync(CheckUserBindCarRequest request)
        //{
        //    var res = _client.PostAsync<CheckUserBindCarRequest, CheckUserBindCarResponse>(ServiceUrl.CheckUserBindCar, request);
        //    return res;
        //}

        /// <summary>
        /// 获取用户绑定的车牌
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<GetUserBindCarListResponse> GetUserBindCarListAsync(GetUserBindCarListRequest request)
        {
            var res = _client.PostAsync<GetUserBindCarListRequest, GetUserBindCarListResponse>(ServiceUrl.GetUserBindCarList, request);
            return res;
        }

        #region 获取会员权益 (定制：仁恒置地)
        /// <summary>
        /// 获取会员权益
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetDzMemberRightResponse GetDzMemberRight(GetDzMemberRightRequest request)
        {
            var res = _client.Post<GetDzMemberRightRequest, GetDzMemberRightResponse>(ServiceUrl.GetDzMemberRight, request);

            return res;
        }

        /// <summary>
        /// 获取会员权益
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<GetDzMemberRightResponse> GetDzMemberRightAsync(GetDzMemberRightRequest request)
        {
            var res = _client.PostAsync<GetDzMemberRightRequest, GetDzMemberRightResponse>(ServiceUrl.GetDzMemberRight, request);

            return res;
        }
        #endregion

        #region 核销会员权益 (定制：仁恒置地)
        /// <summary>
        /// 核销会员权益
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel UseDzMemberRight(UseDzMemberRightRequest request)
        {
            var res = _client.Post<UseDzMemberRightRequest, ResponseModel>(ServiceUrl.UseDzMemberRight, request);

            return res;
        }

        /// <summary>
        /// 核销会员权益
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<ResponseModel> UseDzMemberRightAsync(UseDzMemberRightRequest request)
        {
            var res = _client.PostAsync<UseDzMemberRightRequest, ResponseModel>(ServiceUrl.UseDzMemberRight, request);

            return res;
        }
        #endregion

        #region 根据订单号查询订单详情
        /// <summary>
        /// 根据订单号查询订单详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public OrderQueryResponse OrderQuery(OrderQueryRequest request)
        {
            var res = _client.Post<OrderQueryRequest, OrderQueryResponse>(ServiceUrl.OrderQuery, request);

            return res;
        }

        /// <summary>
        /// 根据订单号查询订单详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<OrderQueryResponse> OrderQueryAsync(OrderQueryRequest request)
        {
            var res = _client.PostAsync<OrderQueryRequest, OrderQueryResponse>(ServiceUrl.OrderQuery, request);

            return res;
        }

        #endregion
    }
}
