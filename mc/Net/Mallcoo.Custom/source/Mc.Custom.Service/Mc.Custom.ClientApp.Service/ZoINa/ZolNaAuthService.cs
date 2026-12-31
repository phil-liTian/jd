using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.ClientApp.API.HostCore.Util;
using Mc.Custom.ClientApp.Repository.DataSync;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.InnerAuth;
using Mc.Custom.Entity.InnerAuth;
using Mc.MallCardHelper;
using MongoDB.Repository;

namespace Mc.Custom.ClientApp.Service.ZoINa
{
    public class ZolNaAuthService
    {
        private static ShopDataSyncLogRepostory shopDataSyncLogRepostory => RepositoryContainer.Resolve<ShopDataSyncLogRepostory>();

        /// <summary>
        /// 人员
        /// </summary>
        private static MLong_CustomRepostory<WYEmployee> wyEmployeeRepo => RepositoryContainer.Resolve<MLong_CustomRepostory<WYEmployee>>();


        /// <summary>
        /// 查询用户信息
        /// </summary>
        /// <param name="ticket"></param>
        /// <returns></returns>
        public static async Task<ResponseModel<string>> ZolNaTicketAuth(string ticket)
        {
           
            var tokenTakeCount = 1;
            
            do {
                // 获取 token
                var token_res = await MallCardOutSideHelper.AnyMallCardAsync(new MVip.Contract.Param.AnyParam
                {
                    MallID = 11752,
                    Method = "GetZoINaToken",
                    Args = new List<string> { tokenTakeCount == 1 ? "0" : "1" }
                });
                if (token_res.Code != 1)
                {
                    return new ResponseModel<string> { Code = 0, Message = token_res.Message };
                }

                var orgsRes = await Task.Factory.StartNew(() => MallCardOutSideHelper.Any(new MVip.Contract.Param.AnyParam
                {
                    MallID = 777,
                    Method = "GetMPUserInfoByTicket",
                    Args = new List<string> { token_res.Data, ticket }
                })).ConfigureAwait(false);
                // 获取用户信息
                if (orgsRes.Code == -1 || orgsRes.Data == null)
                {
                    return new ResponseModel<string> { Code = 0, Message = orgsRes.Message ?? "ticket信息有误" };
                }
                var ssoOrgs = orgsRes.Data.Response.ToObject<MerchantResult<SSOUserModel>>();
                if (ssoOrgs.success)
                {
                    await RedisServiceClient.CacheInstance.SetAsync<string>("ZolNaAccountID_" + ssoOrgs.result.merchant.userName, ticket, TimeSpan.FromDays(1));
                    return new ResponseModel<string> { Data = ssoOrgs.result.merchant.userName };
                }
                if (ssoOrgs.code != 500)
                {
                    return new ResponseModel<string> { Code = 0, Message = orgsRes.Message ?? "ticket信息有误" };
                }
                tokenTakeCount += 1;
            }
            while (tokenTakeCount < 3);
            return new ResponseModel<string> { Code = 0, Message = "获取ticket失败" };
        }

        /// <summary>
        /// 查询用户信息
        /// </summary>
        /// <param name="ticket"></param>
        /// <returns></returns>
        public static async Task<ResponseModel<string>> CheckUserTicket(string ticket)
        {
            // 获取 token
            var token_res = await MallCardOutSideHelper.AnyMallCardAsync(new MVip.Contract.Param.AnyParam
            {
                MallID = 11756,
                Method = "CheckUserTicket",
                Args = new List<string> { ticket }
            });
            if (token_res.Code != 1)
            {
                return new ResponseModel<string> { Code = 0, Message = token_res.Message };
            }
            // 验证用户是否存在
            var user = await wyEmployeeRepo.GetAsync(x => (x.AccountName == token_res.Data || x.EmployeeID == token_res.Data) && x.Status == Mall.Enum.Status.Normal);
            if (user != null)
            {
                return new ResponseModel<string> { Data = user.AccountName };
            }
            return new ResponseModel<string> { Data = token_res.Data };
        }

        /// <summary>
        /// 中南集团账号sso
        /// </summary>
        /// <param name="ticket"></param>
        /// <returns></returns>
        public static async Task<ResponseModel<string>> ZolNaMallTicketAuth(string ticket)
        {
            var cache_key = "ZolNaBPM_Ticket_" + ticket;
            var acccountId = await RedisServiceClient.CacheInstance.GetAsync<string>(cache_key);
            if (!string.IsNullOrEmpty(acccountId))
            {
                return new ResponseModel<string> { Data = acccountId };
            }
            // 获取 token
            var token_res = await MallCardOutSideHelper.AnyAsync(new MVip.Contract.Param.AnyParam
            {
                MallID = 777,
                Method = "GetZoINaMallUserID",
                Args = new List<string> { ticket }
            });
            if (token_res.Code != 1)
            {
                return new ResponseModel<string> { Code = 0, Message = token_res.Message };
            }
            if (string.IsNullOrEmpty(token_res.Data.Response))
                return new ResponseModel<string> { Code = 0, Message = "token已失效" };
            // yes
            // 2021065
            var tokens = token_res.Data.Response.Split('\n');
            if (tokens.Length >= 2 && tokens[0] == "yes")
            {
                await RedisServiceClient.CacheInstance.SetAsync<string>(cache_key, tokens[1], TimeSpan.FromDays(1));
                return new ResponseModel<string> { Data = tokens[1] };
            }

            return new ResponseModel<string> { Code = 0, Message = "token已失效" };
        }


        public static async Task<ResponseModel<MPUserModel>> ZolNaUserInfo(string accountID)
        {
            // 获取 token
            var token_res = await MallCardOutSideHelper.AnyMallCardAsync(new MVip.Contract.Param.AnyParam
            {
                MallID = 11752,
                Method = "GetZoINaToken",
                Args = new List<string> { "0" }
            });
            if (token_res.Code != 1)
            {
                return new ResponseModel<MPUserModel> { Code = 0, Message = token_res.Message };
            }
            var ticket = await RedisServiceClient.CacheInstance.GetAsync<string>("ZolNaAccountID_" + accountID);
            if (string.IsNullOrEmpty(ticket))
            {
                return new ResponseModel<MPUserModel> { Code = 0, Message = "ticket信息有误" };
            }
            var orgsRes = await Task.Factory.StartNew(() => MallCardOutSideHelper.Any(new MVip.Contract.Param.AnyParam
            {
                MallID = 777,
                Method = "GetMPUserInfoByTicket",
                Args = new List<string> { token_res.Data, ticket }
            })).ConfigureAwait(false);
            // 获取用户信息
            if (orgsRes.Code == -1 || orgsRes.Data == null)
            {
                return new ResponseModel<MPUserModel> { Code = 0, Message = orgsRes.Message ?? "ticket信息有误" };
            }
            var ssoOrgs = orgsRes.Data.Response.ToObject<MerchantResult<SSOUserModel>>();
            if (!ssoOrgs.success)
            {
                return new ResponseModel<MPUserModel> { Code = 0, Message = orgsRes.Message ?? "ticket信息有误" };
            }
            // 查询项目
            long mallid = 0;
            var configs = await GetProjectConfigs<List<ShopConfig>>("ZoINaShopSync_Extention");
            if (configs == null || !configs.Any(e=>e.ItemNames.Contains(ssoOrgs.result.merchant.hpsOrgCode)))
            {
                var mall_res = await Mc.Mall.Client.APIClient.GetInstance.GetMallInfoList(new Mall.Service.ContractModel.GetMallInfoListRequest
                {
                    MainID = ssoOrgs.result.merchant.hpsOrgCode
                });
                if (mall_res.Code != 1 || mall_res.Data == null || mall_res.Data.Count == 0)
                {
                    return new ResponseModel<MPUserModel> { Code = 0, Message = "无匹配的项目" };
                }
                mallid = mall_res.Data.First().MallID;
            }
            else
            {
                mallid = configs.FirstOrDefault(e => e.ItemNames.Contains(ssoOrgs.result.merchant.hpsOrgCode)).MallID;
            }
            

            // 查商户
            long? shopID = null;
            if (ssoOrgs.result.merchant.category == 0)
            {
                var shopShip = await shopDataSyncLogRepostory.GetAsync(e => e.OnlineSyncStatus == Enum.DataSync.DataSyncStatus.Success
                    && e.ShopCode == ssoOrgs.result.merchant.id && e.MallID == mallid);
                if (shopShip == null || shopShip.OnlineShopID == 0)
                {
                    return new ResponseModel<MPUserModel> { Code = 0, Message = "商户信息未关联" };
                }
                shopID = shopShip?.OnlineShopID;
            }

            return new ResponseModel<MPUserModel>
            {
                Data = new MPUserModel
                {
                    AccountID = ssoOrgs.result.merchant.userName,
                    AccountName = ssoOrgs.result.merchant.name,
                    UserType = ssoOrgs.result.merchant.category == 0 ? 3 : 2,
                    MallIDList = new List<long> { mallid },
                    RoleCode = ssoOrgs.result.merchant.category == 0 ? "ZolNaShopManager" : "ZolNaMallManager",
                    OrgNo = shopID.HasValue ? shopID.Value.ToString() : mallid.ToString()
                }
            };
        }

        private static async Task<T> GetProjectConfigs<T>(string configKey) where T : class
        {
            var mallExtentionConfig = await MallExtentionConfigService.GetMallExtentionConfig(new Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
            {
                MallID = 10327,
                ConfigKey = configKey
            });
            if (mallExtentionConfig.Code != 1)
            {
                return default(T);
            }
            var configs = mallExtentionConfig.Data.ConfigValue.ToJsonObject<T>();
            return configs;
        }
    }
}
