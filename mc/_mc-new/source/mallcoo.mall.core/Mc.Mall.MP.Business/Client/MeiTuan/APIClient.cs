using System;
using System.Threading.Tasks;
using Mc.Tuan.API.ContractModel.Refund;
using Raven.Rpc.HttpProtocol;
using Mc.MeiTuan.ContractModel;
namespace Mc.MeiTuan
{
    public class APIClient
    {
        private static APIClient _instance = null;

        private RpcHttpClient _client;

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

        private APIClient(RpcHttpClient client)
        {
            _client = client;
        }

        public static void Init(RpcHttpClient client)
        {
            _instance = new APIClient(client);
        }


        public async Task<AppKeyResponse> GetAppKeyAsync(AppKeyRequest request)
        {
            return await _client.PostAsync<AppKeyRequest, AppKeyResponse>("/inner/AppKey/GetAppKey", request);
        }

        public ResponseModel SessionAuthorization(SessionAuthorizationRequest request)
        {
            return _client.Post<SessionAuthorizationRequest, ResponseModel>("/inner/AppKey/SessionAuthorization", request);
        }


    }
}
