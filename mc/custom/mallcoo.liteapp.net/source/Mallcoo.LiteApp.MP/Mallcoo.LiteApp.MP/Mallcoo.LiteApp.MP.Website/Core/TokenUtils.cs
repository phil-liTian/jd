using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace Mallcoo.LiteApp.MP.Core
{
    public class TokenUtils
    {
        /// <summary>
        /// 获取AccessToken
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<Mc.OPService.ContractModel.ResponseModel<string>> GetAppAccessToken(Mc.OPService.ContractModel.AccessTokenRequest request)
        {
            var response = await Mc.OPService.Client.APIClient.GetInstance.GetMiniAccessTokenAsync(request);
            return response;
        }

        /// <summary>
        /// 获取开放平台的token
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<Mc.OPService.ContractModel.ResponseModel<string>> GetOPTokenAsync(Mc.OPService.ContractModel.GetCATokenRequest request)
        {
            var response = await Mc.OPService.Client.APIClient.GetInstance.GetCATokenAsync(request);
            return response;
        }
    }
}