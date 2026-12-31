
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.Service.ContractModel.Areas.UserAuth;
using Raven.Rpc.HttpProtocol;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Auth.Client
{
    public partial class AuthAPIClient
    {
        private static AuthAPIClient _instance = null;
        private RpcHttpClient _client;

        /// <summary>
        /// 获取实例
        /// </summary>
        public static AuthAPIClient GetInstance
        {
            get
            {
                if (_instance == null)
                {
                    throw new Exception("请先执行AuthAPIClient.Init初始化方法");
                }
                return _instance;
            }
        }

        /// <summary>
        /// 构造函数
        /// </summary>
        private AuthAPIClient(RpcHttpClient client)
        {
            _client = client;
        }

        /// <summary>
        /// 初始化
        /// </summary>
        public static void Init(RpcHttpClient client)
        {
            _instance = new AuthAPIClient(client);
        }
        /// <summary>
        /// 获取用户ID
        /// </summary>
        /// <param name="requestModel"></param>
        /// <returns></returns>
        public ResponseModel<long> GetUID(UserAuthRequest requestModel)
        {
            var res = _client.Post<UserAuthRequest, ResponseModel<long>>(AuthAPIClientUrl.UserToken_GetUID, requestModel);
            return res;
        }

        /// <summary>
        /// 获取用户基本信息
        /// </summary>
        /// <param name="requestModel"></param>
        /// <returns></returns>
        public  UserInfoResponse GetUserInfo(UserAuthRequest requestModel)
        {
            var res = _client.Post<UserAuthRequest, UserInfoResponse>(AuthAPIClientUrl.UserToken_GetUserInfo, requestModel);
            return res;
        }
    }
}
