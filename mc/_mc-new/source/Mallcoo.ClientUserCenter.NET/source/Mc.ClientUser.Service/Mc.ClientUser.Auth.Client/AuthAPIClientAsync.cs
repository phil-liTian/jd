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
        

        /// <summary>
        /// 获取用户IDAsync
        /// </summary>
        /// <param name="requestModel"></param>
        /// <returns></returns>
        public async Task<ResponseModel<long>> GetUIDAsync(UserAuthRequest requestModel)
        {
            var res = await _client.PostAsync<UserAuthRequest, ResponseModel<long>>(AuthAPIClientUrl.UserToken_GetUID, requestModel).ConfigureAwait(false);
            return res;
        }

        /// <summary>
        /// 获取用户基本信息
        /// </summary>
        /// <param name="requestModel"></param>
        /// <returns></returns>
        public async Task<UserInfoResponse> GetUserInfoAsync(UserAuthRequest requestModel)
        {
            var res = await _client.PostAsync<UserAuthRequest, UserInfoResponse>(AuthAPIClientUrl.UserToken_GetUserInfo, requestModel).ConfigureAwait(false);
            return res;
        }

    }
}
