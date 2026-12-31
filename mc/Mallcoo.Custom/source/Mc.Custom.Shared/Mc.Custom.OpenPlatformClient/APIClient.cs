using Mc.Custom.OpenPlatformClient.ContractModel;
using Raven.Rpc.HttpProtocol;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mc.Custom.OpenPlatformClient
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
                    throw new Exception("请先执行OpenPlatformClient.Init初始化方法");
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
        /// 新增商户外部ID关联
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<BaseResponse> AddThirdPartyShopCode(AddThirdPartyShopCodeRequest request)
        {
            return await _client.PostAsync<AddThirdPartyShopCodeRequest, BaseResponse>("Developers/AddThirdPartyShopCode", request);
        }

        /// <summary>
        /// 新增或修改 商户外部ID关联
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<BaseResponse> UpdateThirdPartyShopCode(AddThirdPartyShopCodeRequest request)
        {
            return await _client.PostAsync<AddThirdPartyShopCodeRequest, BaseResponse>("Developers/UpdateThirdPartyShopCode", request);
        }

        /// <summary>
        /// 查询第三方开发者
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<BaseResponse<List<DeveloperInfo>>> GetDeveloperInfoList(GetDeveloperInfoListRequest request)
        {
            return await _client.PostAsync<GetDeveloperInfoListRequest, BaseResponse<List<DeveloperInfo>>>("Developers/GetDeveloperInfoList", request);
        }
    }
}
