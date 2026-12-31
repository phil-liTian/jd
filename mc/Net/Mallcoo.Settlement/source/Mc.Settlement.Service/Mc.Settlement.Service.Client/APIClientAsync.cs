using Mc.Settlement.Service.ContractModel;
using Raven.Rpc.HttpProtocol;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Settlement.Service.Client
{
    public partial class APIClient
    {
        private static APIClient _instance = null;
        private RpcHttpClient _client;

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
        private APIClient(RpcHttpClient client)
        {
            _client = client;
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
        /// 业务资金预操作
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PreUseResponse> PreAsync(PreUseRequest request)
        {
            var res = await _client.PostAsync<PreUseRequest, PreUseResponse>(APIUrl.Pre, request);
            return res;
        }

        /// <summary>
        /// 业务资金确认操作
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> EnsureAsync(EnsureUseRequest request)
        {
            var res = await _client.PostAsync<EnsureUseRequest, ResponseModel>(APIUrl.Ensure, request);
            return res;
        }
        /// <summary>
        /// 获取业务资金
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<CashPoolMoneyResponse> GetCashPoolMoneyAsync(CashPoolMoneyRequest request)
        {
            var res = await _client.PostAsync<CashPoolMoneyRequest, CashPoolMoneyResponse>(APIUrl.GetCashPoolMoney, request);
            return res;
        }
        
    }
}
