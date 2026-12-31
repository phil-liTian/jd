using Mc.Park.Service.ContractModel;
using Raven.Rpc.HttpProtocol;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace Mc.Park.ClientApp.WebSite.Util
{
    /// <summary>
    /// 猫酷API
    /// </summary>
    public partial class McApi
    {
        private static McApi _instance = null;
        private RpcHttpClient _client;
        private Func<string> tokenFunc;

        /// <summary>
        /// 获取实例
        /// </summary>
        public static McApi GetInstance
        {
            get
            {
                if (_instance == null)
                {
                    throw new Exception("请先执行MallcooAPIClient.Init初始化方法");
                }
                return _instance;
            }
        }

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="client"></param>
        private McApi(RpcHttpClient client)
        {
            _client = client;
            _client.RequestContentDataHandler += APIClient_RequestContentDataHandler;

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
            _instance = new McApi(client);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="tokenFunc"></param>
        public void RegisterTokenFunc(Func<string> tokenFunc)
        {
            this.tokenFunc = tokenFunc;
        }

        #region 获取可支付类型
        /// <summary>
        /// 获取可支付类型
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<GetPayTypesResponse> GetPayTypes(GetPayTypesRequest request)
        {
            var res = _client.InvokeAsync<GetPayTypesResponse>("pay/getpaytype_v2", request.GetDictionary(), timeout: 30000);
            return res;
        }
        #endregion

        #region 支付停车费
        /// <summary>
        /// 支付停车费
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<PayOrderSPResponse> PayOrderSP(PayOrderSPRequest request)
        {
            var res = _client.InvokeAsync<PayOrderSPResponse>("V2/ParkFee/PayOrder_SP", request.GetDictionary(), timeout: 30000);
            return res;
        }
        #endregion
    }
}