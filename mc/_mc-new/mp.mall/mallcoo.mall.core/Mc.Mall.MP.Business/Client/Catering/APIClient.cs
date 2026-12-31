using Mc.Catering.ClientApp.Service.ContractModel;
using Raven.Rpc.HttpProtocol;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Catering.Client
{
    public class APIClient
    {
        private static APIClient _instance = null;

        private RpcHttpClient _client;

        private Func<string> tokenFunc;
        public static APIClient GetInstance
        {
            get
            {
                if (_instance == null)
                {
                    throw new Exception("请先执行CateringAPIClient.Init初始化方法");
                }

                return _instance;
            }
        }
        private APIClient(RpcHttpClient client)
        {
            _client = client;
            _client.RequestContentDataHandler += APIClient_RequestContentDataHandler;
            _client.OnRequest += _client_OnRequest;
            _client.OnResponse += _client_OnResponse;
            _client.OnError += _client_OnError;
        }
        private void _client_OnError(Exception ex, HttpRequestMessage request, RpcContext rpcContext)
        {
        }

        private void _client_OnResponse(HttpResponseMessage response, RpcContext rpcContext)
        {
        }

        private void _client_OnRequest(HttpRequestMessage request, RpcContext rpcContext)
        {
        }

        private void APIClient_RequestContentDataHandler(ref object data)
        {
            if (tokenFunc != null)
            {
                RequestModel requestModel = data as RequestModel;
                if (requestModel != null)
                {
                    requestModel.Header.Token = tokenFunc();
                }
            }
        }
        public static void Init(RpcHttpClient client)
        {
            _instance = new APIClient(client);
        }

        //
        // 参数:
        //   tokenFunc:
        public void RegisterTokenFunc(Func<string> tokenFunc)
        {
            this.tokenFunc = tokenFunc;
        }
        public async Task<Mc.Catering.ClientApp.Service.ContractModel.ResponseModel<GetOrderRulesModel>> GetDefaultOrderRule(GetOrderRulesRequest request)
        {
            return await _client.PostAsync<GetOrderRulesRequest, Mc.Catering.ClientApp.Service.ContractModel.ResponseModel<GetOrderRulesModel>>("/Restaurant/GetDefaultOrderRule", request);
        }

        //
        // 摘要:
        //     是否开启了点菜
        //
        // 参数:
        //   request:
        public async Task<Mc.Catering.ClientApp.Service.ContractModel.ResponseModel<GetOrderDishesStatusModel>> GetOrderDishesBatch(GetOrderDishesStatusRequest request)
        {
            return await _client.PostAsync<GetOrderDishesStatusRequest, Mc.Catering.ClientApp.Service.ContractModel.ResponseModel<GetOrderDishesStatusModel>>("/Restaurant/GetOrderDishesBatch", request);
        }

        //
        // 摘要:
        //     开通/关闭VIP排队
        //
        // 参数:
        //   request:
        public async Task<ResponseModel> OpenVIP(OpenVipRequest request)
        {
            return await _client.PostAsync<OpenVipRequest, ResponseModel>("/Restaurant/OpenVip", request);
        }
    }
}
