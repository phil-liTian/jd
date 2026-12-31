using Mc.ClientUser.Service.ContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Service.StandardClient
{
    public partial class APIClient
    {
        /// <summary>
        /// Get用户Async
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<UserGetResponse> GetUserAsync(UserGetRequest request)
        {
            var res = await _client.PostAsync<UserGetRequest, UserGetResponse>(APIUrl.GetUser, request);
            return res;
        }
        /// <summary>
        /// Get会员Async
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<MallCardGetResponse> GetMallCardAsync(MallCardGetRequest request)
        {
            var res = await _client.PostAsync<MallCardGetRequest, MallCardGetResponse>(APIUrl.GetMallCard, request);
            return res;
        }
        /// <summary>
        /// 更改积分
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<BonusPostResponse> ModifyVipBonusAsync(BonusPostRequest request)
        {
            var res = await _client.PostAsync<BonusPostRequest, BonusPostResponse>(APIUrl.ModifyVipBonus, request);
            return res;
        }
        /// <summary>
        /// 积分回滚接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<BonusRollbackResponse> BonusRollbackAsync(BonusRollbackRequest request)
        {
            var res = await _client.PostAsync<BonusRollbackRequest, BonusRollbackResponse>(APIUrl.BonusRollback, request);
            return res;
        }
        /// <summary>
        /// 获取lightuid
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetLightUIDResponse> GetLightUIDAsync(GetLightUIDRequest request)
        {
            return await _client.PostAsync<GetLightUIDRequest, GetLightUIDResponse>(APIUrl.GetLightUID, request);
        }
        #region GetConsumeBonusList
        /// <summary>
        /// 获取消费积分记录详情（提供给开放平台）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetConsumeBonusModelResponse> GetConsumeBonusListAsync(GetConsumeBonusModelRequest request)
        {
            var res = await _client.PostAsync<GetConsumeBonusModelRequest, GetConsumeBonusModelResponse>(APIUrl.GetConsumeBonusList, request);
            return res;
        }
        #endregion
        /// <summary>
        /// 获取用户信息For 开放接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetUserForOpenResponse> GetUserForOpenAsync(GetUserForOpenRequest request)
        {
            var res = await _client.PostAsync<GetUserForOpenRequest, GetUserForOpenResponse>(APIUrl.GetUserForOpen, request);
            return res;
        }

        /// <summary>
        /// 获取 SNS用户OpenID
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetUserSNSInfoResponse> GetUserSNSInfoAsync(GetUserSNSInfoRequest request)
        {
            var res = await _client.PostAsync<GetUserSNSInfoRequest, GetUserSNSInfoResponse>(APIUrl.GetUserSNSInfo, request);
            return res;
        }

        /// <summary>
        /// 积分回滚
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ModifyVipBonusRevokeResponse> ModifyVipBonusRevokeAsync(ModifyVipBonusRevokeRequest request)
        {
            var res =await _client.PostAsync<ModifyVipBonusRevokeRequest, ModifyVipBonusRevokeResponse>(APIUrl.ModifyVipBonusRevoke, request);
            return res;
        }
    }
}
