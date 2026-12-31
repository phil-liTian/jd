using Mc.Custom.ClientApp.API.HostCore.Util;
using Mc.MallCardHelper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.SSO
{
    /// <summary>
    /// 咸阳机场
    /// </summary>
    public class XYJCService
    {
        private static readonly string Redis_SSO_Code_Prex = "XYJCSSO:Code_";
        private static readonly string Redis_DD_Code_Prex = "XYJCSSO:DDTalkingCode";


        /// <summary>
        /// code校验生成token
        /// </summary>
        /// <param name="code"></param>
        /// <returns></returns>
        public static async Task<ContractModel.ResponseModel<string>> GetTokenByCode(string code)
        {
            var accountId = await RedisServiceClient.CacheInstance.GetAsync<string>(Redis_SSO_Code_Prex + code);
            if (!string.IsNullOrEmpty(accountId))
                return new ContractModel.ResponseModel<string> { Data = accountId };
            // 获取 token
            var tokenRes = await GetAccessToken() ;
            if (tokenRes.Code == 1 && !string.IsNullOrEmpty(tokenRes.Data))
            {
                // token换用户
                var user_res = await MallCardOutSideHelper.AnyAsync(new MVip.Contract.Param.AnyParam
                {
                    MallID = 777,
                    Method = "GetDDUserByToken",
                    Args = new List<string> { tokenRes.Data, code }
                });
                if (user_res.Code != 1 || !user_res.Data.IsSuccess)
                {
                    return new ContractModel.ResponseModel<string> { Code = 0, Message = user_res.Data.ExceptionMessage };
                }
                accountId = user_res.Data.Response.GetJsonString("result").GetJsonString("name");
                if (string.IsNullOrEmpty(accountId))
                {
                    return new ContractModel.ResponseModel<string> { Code = 0, Message = "用户信息有误" };
                }
                await RedisServiceClient.CacheInstance.SetAsync(Redis_SSO_Code_Prex + code, accountId, TimeSpan.FromMinutes(100));
                return new ContractModel.ResponseModel<string> { Data = accountId };
            }

            return new ContractModel.ResponseModel<string> { Code = 0, Message = tokenRes.Message };
        }

        /// <summary>
        /// 钉钉接口accesstoken
        /// </summary>
        /// <returns></returns>
        public static async Task<ContractModel.ResponseModel<string>> GetAccessToken()
        {
            var token = await RedisServiceClient.CacheInstance.GetAsync<string>(Redis_DD_Code_Prex);
            if (!string.IsNullOrEmpty(token))
                return new ContractModel.ResponseModel<string> { Code = 1, Data = token };
            var token_res = await MallCardOutSideHelper.AnyAsync(new MVip.Contract.Param.AnyParam
            {
                MallID = 777,
                Method = "GetDDAccessToken",
                Args = new List<string> {  }
            });
            if (token_res.Code != 1 || !token_res.Data.IsSuccess)
            {
                return new ContractModel.ResponseModel<string> { Code = 0, Message = token_res.Data.ExceptionMessage };
            }
            token = token_res.Data.Response.GetJsonString("access_token");
            await RedisServiceClient.CacheInstance.SetAsync(Redis_DD_Code_Prex, token, TimeSpan.FromSeconds(int.Parse(token_res.Data.Response.GetJsonString("expires_in")) - 600));
            return new ContractModel.ResponseModel<string> { Code = 1, Data = token };
        }
    }
}
