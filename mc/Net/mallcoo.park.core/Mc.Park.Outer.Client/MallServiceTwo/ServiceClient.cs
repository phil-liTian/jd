using Mc.MallServiceTwo.Service.ContractModel;
using Raven.Rpc.HttpProtocol;
using Raven.Rpc.IContractModel;
using System;
using System.Threading.Tasks;

namespace Mc.MallServiceTwo.Service.Client
{
    /// <summary>
    /// 
    /// </summary>
    public class ServiceClient
    {
        private static ServiceClient _instance = null;
        private RpcHttpClient _client;
        private Func<string> tokenFunc;

        /// <summary>
        /// 
        /// </summary>
        public static ServiceClient GetInstance
        {
            get
            {
                if (_instance == null)
                {
                    throw new Exception("请先执行ServiceClient.Init初始化方法");
                }
                return _instance;
            }
        }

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

        /// <summary>
        /// 获取楼层信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetFloorParkingResponse> GetFloorParkingAsync(GetFloorParkingRequest request)
        {
            var res = await _client.PostAsync<GetFloorParkingRequest, GetFloorParkingResponse>(ServiceUrl.GetFloorParking, request);
            return res;
        }

    }
}
