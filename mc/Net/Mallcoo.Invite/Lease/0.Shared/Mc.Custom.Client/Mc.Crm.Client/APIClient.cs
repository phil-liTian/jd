using System;
using System.Threading.Tasks;
using Mc.Crm.Client.ContractModel;
using Raven.Rpc.HttpProtocol;

namespace Mc.Crm.Client
{
    public class APIClient
    {
        #region 定义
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
                    throw new Exception("请先执行CrmClient.Init初始化方法");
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
        }

        public static void Init(RpcHttpClient rpcHttpClient)
        {
            _instance = new APIClient(rpcHttpClient);
        }
        #endregion

        /// <summary>
        /// 根据单号进行消费积分
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel<ConsumeBonusResult>> Consume(ConsumeBonusRequest request)
        {
            return await _client.PostAsync<ConsumeBonusRequest, ResponseModel<ConsumeBonusResult>>("api/v1/trade/tradeScore", request);
        }

    }
}
