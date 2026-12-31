using Mc.Tuan.AllClientService.Entity;
using Mc.Tuan.Util;
using Raven.Rpc.HttpProtocol;

namespace Mc.Tuan.AllClientService
{
    /// <summary>
    /// 企微服务客户端
    /// </summary>
    public class EnterpriseServiceClient
    {

        static Log _log = new Log("EnterpriseServiceClient");

        #region 初始化

        private static EnterpriseServiceClient _instance = null;
        private RpcHttpClient _client;

        #endregion
        #region 获取实例

        /// <summary>
        /// 获取实例
        /// </summary>
        public static EnterpriseServiceClient GetInstance
        {
            get
            {
                if (_instance == null)
                {
                    throw new Exception("请先执行" + nameof(EnterpriseServiceClient) + ".Init初始化方法");
                }
                return _instance;
            }
        }

        #endregion

        #region 构造函数

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="client"></param>
        private EnterpriseServiceClient(RpcHttpClient client)
        {
            _client = client;
        }

        #endregion

        #region 初始化方法

        /// <summary>
        /// 初始化方法
        /// </summary>
        /// <param name="client"></param>
        public static void Init(RpcHttpClient client)
        {
            _instance = new EnterpriseServiceClient(client);
        }

        #endregion

        /// <summary>
        /// 变更企微配置状态
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="goodsId"></param>
        /// <param name="businessType"></param>
        /// <returns></returns>
        public async Task<StandardResponseModel<BusinessConfigUpdateStatusResponse>> BusinessConfigUpdateStatus(BusinessConfigUpdateStatusRequest request)
        {
            string methodPath = "businessConfig/updateStatus";
            return await _client.PostAsync<BusinessConfigUpdateStatusRequest, StandardResponseModel<BusinessConfigUpdateStatusResponse>>(methodPath, request);
        }

        /// <summary>
        /// 查询商场企微授权信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<StandardResponseModel<BusinessConfigGetMallAuthorizeResponse>> GetMallAuthorize(BusinessConfigGetMallAuthorizeRequest request)
        {
            string methodPath = "businessConfig/getMallAuthorize";
            return await _client.PostAsync<BusinessConfigGetMallAuthorizeRequest, StandardResponseModel<BusinessConfigGetMallAuthorizeResponse>>(methodPath, request);
        }
    }
}
