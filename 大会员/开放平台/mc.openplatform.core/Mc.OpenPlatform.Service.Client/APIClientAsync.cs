using Mc.OpenPlatform.Service.ContractModel;
using Mc.OpenPlatform.Service.ContractModel.DTO.Service.V1.Identity;
using Mc.OpenPlatform.Service.ContractModel.DTO.Service.V1.ThirdParty;
using Mc.OpenPlatform.Service.ContractModel.DTO.Service.V1.User;
using Mc.OpenPlatform.Service.ContractModel.DTO.Service.V1.User.Model;
using Mc.OpenPlatform.Service.ContractModel.DTO.Service.V1.User.Param;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.Service.Client
{
    /// <summary>
    /// 开放平台接口客户端
    /// </summary>
    public partial class APIClient
    {
        /// <summary>
        /// 根据UserID + TPSTID + UserType.SP_Lapp（默认）获取其对应的OpenUser【异步】
        /// 如果没有，则新增一条，并将新赠的返回
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetOpenUserByCreateResponse> GetOpenUserByCreateAsyncV1(GetOpenUserByCreateParam request)
        {
            var res = await _client.PostAsync<GetOpenUserByCreateParam, GetOpenUserByCreateResponse>(APIUrl.GetOpenUserByCreateV1, request);
            return res;
        }

        /// <summary>
        /// 根据UserID + DevID + MallID对应的ProjectID + UserType.SP_Lapp（默认）获取其对应的OpenUser【异步】
        /// 如果没有，则新增一条，并将新增的OpenUser返回
        /// </summary>
        /// <param name="request"></param>
        public async Task<GetOpenUserByDevIDResponse> GetOpenUserByDevIDAsyncV1(GetOpenUserByDevIDParam request)
        {
            var res = await _client.PostAsync<GetOpenUserByDevIDParam, GetOpenUserByDevIDResponse>(APIUrl.GetOpenUserByDevIDV1, request);
            return res;
        }

        /// <summary>
        /// 根据PublicKey来获取对应的应用信息【异步】
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetAppByPubKeyResponse> GetAppByPubKeyAsyncV1(GetAppByPubKeyParam request)
        {
            var res = await _client.PostAsync<GetAppByPubKeyParam, GetAppByPubKeyResponse>(APIUrl.GetAppByPubKeyV1, request);
            return res;
        }

        /// <summary>
        /// 根据用户账号信息 + 第三方商户外部编号 获取其对应的猫酷商户ID【异步】
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel<long>> GetShopIDByThirdCodeV1Async(GetShopIDByThirdCodeParam request)
        {
            var res = await _client.PostAsync<GetShopIDByThirdCodeParam, ResponseModel<long>>(APIUrl.GetShopIDByThirdCode, request);
            return res;
        }


        /// <summary>
        /// 根据第三方平台ID获取商户列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel<List<ThirdPartyShopCodeModel>>> GetShopIDListByThirdAsync(GetShopIDListByThirdParam request)
        {
            var res = await _client.PostAsync<GetShopIDListByThirdParam, ResponseModel<List<ThirdPartyShopCodeModel>>>(APIUrl.GetShopIDListByThird, request);
            return res;
        }

        /// <summary>
        /// 根据OpenUserID + DevID + MallID对应的ProjectID + UserType.SP_Lapp（默认）获取其对应的User
        /// </summary>
        /// <param name="request"></param>
        public async Task<GetUserByOpenUIDResponse> GetUserByOpenUIDAsync(GetUserByOpenUIDParam request)
        {
            var res = await _client.PostAsync<GetUserByOpenUIDParam, GetUserByOpenUIDResponse>(APIUrl.GetUserByOpenUID, request);
            return res;
        }

        #region 小程序Oauth接口  包含接口检查，创建Ticket
        /// <summary>
        /// 检查接口权限
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<CheckAPIAuthorityResponse> CheckAPIAuthorityAsync(CheckAPIAuthorityParam request)
        {
            var res = await _client.PostAsync<CheckAPIAuthorityParam, CheckAPIAuthorityResponse>(APIUrl.CheckAPIAuthority, request);
            return res;
        }
        /// <summary>
        /// 根据UserID + DevID + MallID对应的ProjectID + UserType.SP_Lapp（默认）生成临时票据
        /// 如果用户不存在，则新增一条，同时新增Ticket返回
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetAuthTempTicketResponse> GetTicketByDevIDAsync(GetTicketByDevIDParam request)
        {
            var res = await _client.PostAsync<GetTicketByDevIDParam, GetAuthTempTicketResponse>(APIUrl.GetTicketByDevID, request);
            return res;
        }

        /// <summary>
        /// 根据UserID + DevID + MallID检查对应的用户是否已做过授权
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<CheckUserAuthorityResponse> CheckIsUserAuthoredAsync(GetTicketByDevIDParam request)
        {
            var res = await _client.PostAsync<GetTicketByDevIDParam, CheckUserAuthorityResponse>(APIUrl.CheckIsUserAuthored, request);
            return res;
        }
        #endregion

        /// <summary>
        /// 开放平台认证、鉴权
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<CheckOpenAuthResponse> CheckOpenAuthAsync(CheckOpenAuthParam request)
        {
            var res = await _client.PostAsync<CheckOpenAuthParam, CheckOpenAuthResponse>(APIUrl.GetCheckOpenAuth, request);

            return res;
        }
        /// <summary>
        /// 根据商户ShopID获取第三方ThirdCode
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel<List<ThirdPartyShopCodeModel>>> GetThirdCodeByShopIDAsync(GetThirdCodeByShopIDParm request)
        {
            var res = await _client.PostAsync<GetThirdCodeByShopIDParm, ResponseModel<List<ThirdPartyShopCodeModel>>>(APIUrl.GetThirdCodeByShopID, request);
            return res;
        }

        /// <summary>
        /// 根据商户ShopID获取第三方商户信息集合
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetThirdShopListResponse> GetThirdPartyShopListByShopIDAsync(GetThirdShopListByShopIDParm request)
        {
            var res = await _client.PostAsync<GetThirdShopListByShopIDParm, GetThirdShopListResponse>(APIUrl.GetThirdPartyShopListByShopID, request);
            return res;
        }

        /// <summary>
        /// 根据商场ID，商户平台ID，商户外部ID获取其对应的猫酷商户ID
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel<long>> GetShopIDByThirdCodeAndTPSIDAsync(GetShopIDByThirdCodeAndTPSIDParam request)
        {
            var res = await _client.PostAsync<GetShopIDByThirdCodeAndTPSIDParam, ResponseModel<long>>(APIUrl.GetShopIDByThirdCodeAndTPSID, request);
            return res;
        }

        /// <summary>
        /// 根据shopID、crmShopID、devShopID任意一个获取商户信息(shopID、crmShopID、devShopID)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetShopInfoModelResponse> GetShopInfoAsync(GetShopInfoParam request)
        {
            var res = await _client.PostAsync<GetShopInfoParam, GetShopInfoModelResponse>(APIUrl.GetShopInfo, request);
            return res;
        }

        /// <summary>
        /// 新增第三方商户关系
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> AddThirdPartyShopCodeAsync(AddThirdPartyShopCodeParam request)
        {
            var res = await _client.PostAsync<AddThirdPartyShopCodeParam, ResponseModel>(APIUrl.AddThirdPartyShopCode, request);
            return res;
        }

        /// <summary>
        /// 获取第三方平台信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetThirdPartyInfoListModelResponse> GetThirdPartyInfoListAsync(GetThirdPartyInfoListParam request)
        {
            var res = await _client.PostAsync<GetThirdPartyInfoListParam, GetThirdPartyInfoListModelResponse>(APIUrl.GetThirdPartyInfoList, request);
            return res;
        }
    }
}
