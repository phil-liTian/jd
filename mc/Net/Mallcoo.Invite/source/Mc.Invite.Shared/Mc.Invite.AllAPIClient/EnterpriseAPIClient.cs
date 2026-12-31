using Mc.Invite.AllAPIClient.Entity;
using Raven.Rpc.HttpProtocol;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Invite.AllAPIClient
{
    /// <summary>
    /// 企微服务客户端
    /// </summary>
    public class EnterpriseAPIClient
    {
        #region 初始化

        private static EnterpriseAPIClient _instance = null;
        private RpcHttpClient _client;

        #endregion
        #region 获取实例

        /// <summary>
        /// 获取实例
        /// </summary>
        public static EnterpriseAPIClient GetInstance
        {
            get
            {
                if (_instance == null)
                {
                    throw new Exception("请先执行" + nameof(EnterpriseAPIClient) + ".Init初始化方法");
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
        private EnterpriseAPIClient(RpcHttpClient client)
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
            _instance = new EnterpriseAPIClient(client);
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


        /// <summary>
        /// 根据猫酷用户ID和二维码配置ID取企微用户信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<StandardResponseModel<CheckMcUserIsFollowerResponse>> CheckMcUserIsFollower(CheckMcUserIsFollowerRequest request)
        {
            string methodPath = "corpUser/checkMcUserIsFollower";
            return await _client.PostAsync<CheckMcUserIsFollowerRequest, StandardResponseModel<CheckMcUserIsFollowerResponse>>(methodPath, request);
        }



        /// <summary>
        /// 根据二维码配置ID  获取企微配置状态
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<StandardResponseModel<GetBusinessConfigResponse>> GetBusinessConfig(GetBusinessConfigRequest request)
        {
            string methodPath = "businessConfig/getConfig";
            return await _client.PostAsync<GetBusinessConfigRequest, StandardResponseModel<GetBusinessConfigResponse>>(methodPath, request);
        }

    }
}
