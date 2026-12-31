using Mc.OpenPlatform.Service2.ContractModel.DTO.Service.Model;
using Mc.OpenPlatform.Service2.ContractModel.DTO.Service.Param;
using Raven.Rpc.HttpProtocol;
using System;

namespace Mc.OpenPlatform.Service2.Client
{
    /// <summary>
    /// 开放平台接口客户端
    /// </summary>
    public partial class APIClient
    {
        #region 初始化

        private static APIClient _instance = null;
        private RpcHttpClient _client;

        #endregion

        #region 获取实例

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

        #endregion

        #region 构造函数

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="client"></param>
        private APIClient(RpcHttpClient client)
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
            _instance = new APIClient(client);
        }

        #endregion


        /// <summary>
        /// 读取接口配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ApiConfigInvokeResponse ApiConfigInvoke(ApiConfigInvokeParam request)
        {
            var res = _client.Post<ApiConfigInvokeParam, ApiConfigInvokeResponse>(APIUrl.ApiConfigInvoke, request);

            return res;
        }

    }
}
