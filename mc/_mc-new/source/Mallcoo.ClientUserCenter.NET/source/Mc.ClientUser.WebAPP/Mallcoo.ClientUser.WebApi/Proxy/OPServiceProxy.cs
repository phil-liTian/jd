using Mc.ClientUser.API.Business.Model;
using Mc.ClientUser.API.HostCore.Models.Yunshanfu;
using Mc.Mall.Code;
using Mc.OPService.ContractModel;
using Mc.OPService.ContractModel.WxMini;
using Mc.OPService.ContractModel.YunShanFu;
using Mc.OPService.Enum;

namespace Mc.ClientUser.API.HostCore
{
    public class OPServiceProxy : IOPServiceProxy
    {
        private readonly PlatForm _plateForm;

        public OPServiceProxy(PlatForm plateForm)
        {
            _plateForm = plateForm;
        }
        
        /// <summary>
        /// 获取用户Token信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="authCode"></param>
        /// <param name="appID"></param>
        /// <returns></returns>
        public async Task<EnvelopeResult<UserTokenModel>> GetUserTokenAsync(long mallID, string authCode, string appID)
        {
            var request = new UserTokenPostRequest()
            {
                MallID = mallID,
                PlatForm = _plateForm,
                code = authCode,
                AppId = appID ?? string.Empty
            };
            var result = await OPService.Client.APIClient.GetInstance.GetUserTokenAsync(request);
            return EnvelopeResult<UserTokenModel>.Of(result.Code.GetValue(), result.Message, result.Data);
        }

        public async Task<EnvelopeResult<YunshanfuAppData>> GetAppConfigAsync(long mallID)
        {
            var result = EnvelopeResult<YunshanfuAppData>.Empty();
            var request = new GetAppConfigRequest()
            {
                MallID = mallID,
                PlatForm = _plateForm
            };
            var response = await OPService.Client.APIClient.GetInstance.GetAppConfigAsync(request);
            result.With(response.Code.GetValue(), response.Message);
            if (result.Data != null)
            {
                result.Data.AppID = response.Data.AppID;
                result.Data.MiniAppID = response.Data.MiniApplicationID;
            }
            return result;
        }

        /// <summary>
        /// 获取云闪付手机号
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="openID"></param>
        /// <param name="accessToken"></param>
        /// <returns></returns>
        public async Task<EnvelopeResult> GetMobileAsync(long mallID, string openID, string accessToken)
        {
            var request = new GetUserMobileRequest()
            {
                AccessToken = accessToken,
                OpenId = openID,
                MallID = mallID,
                PlatForm = _plateForm
            };
            var result = await OPService.Client.APIClient.GetInstance.GetUserMobileAsync(request);
            return EnvelopeResult.Of(result.Code.GetValue(), result.Message, result.Data?.Mobile ?? string.Empty);
        }

        /// <summary>
        /// 获取会员卡领卡链接
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="templateID"></param>
        /// <returns></returns>
        public async Task<EnvelopeResult> GetCardActivateUrlApplyAsync(long mallID, string templateID)
        {
            var request = new CardActivateurlApplyRequest()
            {
                CardTemplateId = templateID,
                MallID = mallID,
                PlatForm = _plateForm
            };
            var result = await OPService.Client.APIClient.GetInstance.CardActivateurlApplyAsync(request);
            return EnvelopeResult.Of(result.Code.GetValue(), result.Message, result.Data ?? string.Empty);
        }

        /// <summary>
        /// 获取商场对应业务的AppID
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<EnvelopeResult> GetAppIDAsync(long mallID)
        {
            var configRequest = new GetAppIdRequest()
            {
                MallID = mallID,
                PlatForm = _plateForm
            };
            var result = await OPService.Client.APIClient.GetInstance.GetAppIDAsync(configRequest);
            
            return EnvelopeResult.Of(result.Code.GetValue(), result.Message, result.Data ?? string.Empty);
        }

        public async Task<EnvelopeResult<WechatDecryptedMobileResult>> DecryptedMobileAsync(WechatDecryptedMobileRequest spec)
        {
            var result = EnvelopeResult<WechatDecryptedMobileResult>.Empty();
            var request = new PhoneNunberAuthorRequest()
            {
                Iv = spec.Iv,
                Code = spec.Code,
                AppID = spec.AppID,
                MallID = spec.MallID,
                EncryptedData = spec.EncryptedData,
                PlatForm = _plateForm
            };
            var response = await OPService.Client.APIClient.GetInstance.GetPhoneNumberExtAsync(request);
            if (response.IsSuccess())
            {
                result.Data.CountryCode = response.Data.CountryCode;
                result.Data.PhoneNumber = response.Data.PhoneNumber;
                result.Data.PurePhoneNumber = response.Data.PurePhoneNumber;
                return result.WithOK();
            }

            return result.With(response.Code.GetValue(), response.Message);
        }
    }
}