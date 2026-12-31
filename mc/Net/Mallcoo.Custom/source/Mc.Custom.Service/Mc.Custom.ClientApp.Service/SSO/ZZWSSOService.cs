using Mc.Custom.ClientApp.API.HostCore.Util;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.InnerAuth;
using Mc.MallCardHelper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ZZW
{
    /// <summary>
    /// 中洲湾sso联登服务
    /// </summary>
    public class ZZWSSOService
    {
        private static readonly string Redis_Code_Prex = "ZZWSSO:Code_";

        /// <summary>
        /// code校验生成token
        /// </summary>
        /// <param name="code"></param>
        /// <returns></returns>
        public static async Task<ResponseModel<string>> GetTokenByCode(string code)
        {
            var accountId = await RedisServiceClient.CacheInstance.GetAsync<string>(Redis_Code_Prex + code);
            if (!string.IsNullOrEmpty(accountId))
                return new ResponseModel<string> { Data = accountId };
            // 获取 token
            var token_res = await MallCardOutSideHelper.AnyAsync(new MVip.Contract.Param.AnyParam
            {
                MallID = 777,
                Method = "GetZZWUserTokenByCode",
                Args = new List<string> { code }
            });
            if (token_res.Code != 1 || !token_res.Data.IsSuccess)
            {
                return new ResponseModel<string> { Code = 0, Message = token_res.Message };
            }
            var token = token_res.Data.Response.GetJsonString("access_token");
            if (!string.IsNullOrEmpty(token))
            {
                // token换用户
                var user_res = await MallCardOutSideHelper.AnyAsync(new MVip.Contract.Param.AnyParam
                {
                    MallID = 777,
                    Method = "GetZZWUserByToken",
                    Args = new List<string> { "Bearer " + token }
                });
                if (user_res.Code != 1 || !user_res.Data.IsSuccess)
                {
                    return new ResponseModel<string> { Code = 0, Message = user_res.Message };
                }
                accountId = user_res.Data.Response.GetJsonString("loginName");
                await RedisServiceClient.CacheInstance.SetAsync(Redis_Code_Prex + code, accountId, TimeSpan.FromMinutes(100));
                return new ResponseModel<string> { Data = accountId };
            }

            return new ResponseModel<string> { Code = 0, Message = "token已失效" };
        }


        public static async Task<ContractModel.ResponseModel<MPUserModel>> ThirdMpUserInfo(int prjID,string accountID)
        {
            var res = await MallCoo.CustomApi.Service.Client.APIClient.GetInstance.QueryThirdUser(new MallCoo.CustomApi.M.ContractModel.Request.JinDi.QueryThirdUserRequest
            {
                AccountID = accountID,
                PrjID = prjID,
                MallID = 0
            });


            if (res.Code == 1)
                return new ContractModel.ResponseModel<MPUserModel>
                {
                    Data = new MPUserModel
                    {
                        AccountID = res.Data.AccountID,
                        AccountName = res.Data.AccountName,
                        MallIDList = res.Data.MallIDList,
                        Mobile = res.Data.Mobile,
                        OrgName = res.Data.OrgName,
                        OrgNo = res.Data.OrgNo,
                        RealName = res.Data.RealName,
                        RoleCode = res.Data.RoleCode,
                        UserType = res.Data.UserType,
                    }
                };
            return new ContractModel.ResponseModel<MPUserModel> { Code = 0, Message = res.Message };
        }
    }
}
