using Raven.Rpc.HttpProtocol;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WuYue.BI.ContractModel;

namespace WuYue.BI.Client
{
    /// <summary>
    /// 接口客户端
    /// </summary>
    public partial class APIClient
    {
        #region 定义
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
                    throw new Exception("WuYue.BI.Client.Init初始化方法");
                }
                return _instance;
            }
        }
        #endregion

        #region 初始化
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

        private void _client_OnRequest(System.Net.Http.HttpRequestMessage request, RpcContext rpcContext)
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
        #endregion

        #region 接口列表
        /// <summary>
        /// 车场空车位、当日车流量推送
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> TrafficAsync(TrafficStatisticsRequest request)
        {
            return await _client.PostAsync<TrafficStatisticsRequest, ResponseModel>(APIUrl.Traffic, request);
        }

        /// <summary>
        /// 进出场推送
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> EntryAndExitAsync(EntryAndExitRequest request)
        {
            return await _client.PostAsync<EntryAndExitRequest, ResponseModel>(APIUrl.EntryAndExit, request);
        }

        /// <summary>
        /// 车牌修正
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> CarNoCorrectAsync(CarNoCorrectRequest request)
        {
            return await _client.PostAsync<CarNoCorrectRequest, ResponseModel>(APIUrl.CarNoCorrect, request);
        }

        /// <summary>
        /// 异常放行
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> AbnormalReleaseAsync(AbnormalReleaseRequest request)
        {
            return await _client.PostAsync<AbnormalReleaseRequest, ResponseModel>(APIUrl.AbnormalRelease, request);
        }

        /// <summary>
        /// 异常放行
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetTrafficResponse> GetTraffic(GetTrafficRequest request)
        {
            return await _client.PostAsync<GetTrafficRequest, GetTrafficResponse>(APIUrl.GetTraffic, request);
        }
        #endregion
    }
}
