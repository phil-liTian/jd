using Mc.Park.Service.ContractModel;
using Raven.Rpc.HttpProtocol;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service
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

        #region 获取停车券
        /// <summary>
        /// 获取停车券
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<GetApiParkCouponResponse> GetApiParkCoupon(GetParkCouponRequest request)
        {
            var requestObj = new
            {
                mid = request.MallID,
                m = request.UID,
            };

            var res = _client.InvokeAsync<GetApiParkCouponResponse>("v2/ParkFee/CouponList", requestObj.GetDictionary(), timeout: 30000);
            return res;
        }
        #endregion

        #region 核销停车券
        /// <summary>
        /// 核销停车券
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<VerifyCouponResponse> VerifyParkCoupon(VerifyCouponRequest request)
        {
            var res = _client.InvokeAsync<VerifyCouponResponse>("v2/ParkFee/VerifyCoupon", request.GetDictionary(), timeout: 30000);
            return res;
        }
        #endregion

        #region 推送模板消息
        /// <summary>
        /// 推送模板消息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<ResponseModel> SendTemplateMessage(SendTemplateMessageRequest request)
        {
            var res = _client.InvokeAsync<ResponseModel>("v2/ParkFee/SendTemplateMessage", request.GetDictionary(), timeout: 30000);
            return res;
        }
        #endregion
    }
}
