using Mc.OpenPlatform.Client.Auth.Models.DTO;
using Raven.Rpc.HttpProtocol;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace Mc.OpenPlatform.Client.Auth.Client
{
    /// <summary>
    /// 
    /// </summary>
    public class APIClient
    {
        /// <summary>
        /// 开放平台认证鉴权
        /// </summary>
        internal const string GetCheckOpenAuth = "Identity/v1/CheckOpenAuth";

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
        /// 开放平台认证、鉴权
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<CheckOpenAuthResponse> CheckOpenAuthAsync(CheckOpenAuthParam request)
        {
            var res = await _client.PostAsync<CheckOpenAuthParam, CheckOpenAuthResponse>(GetCheckOpenAuth, request);

            return res;
        }


    }
}