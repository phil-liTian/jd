using Mallcoo.LiteApp.Business;
using Mallcoo.LiteApp.Business.Ioc;
using Mallcoo.LiteApp.Code;
using Mallcoo.LiteApp.Service.ContractModel;
using Mallcoo.LiteApp.Service.ContractModel.DTO.Service;
using Mallcoo.LiteApp.Service.Repository;
using Microsoft.Extensions.DependencyInjection;
using System.Text;

namespace Mallcoo.LiteApp.API.Service
{

    [DependencyIoc(typeof(CommonService))]
    /// <summary>
    /// 通用服务
    /// </summary>
    public class CommonService
    {
        private WxMiniAppConfigRepository wxminiAppConfigRep = GlobalAppContext.ServiceProvider.GetRequiredService<WxMiniAppConfigRepository>();

        /// <summary>
        /// 解密微信数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<APIResponse<DecryptWeChatDataResponse>> DecryptWeChatData(DecryptWeChatDataRequest request)
        {
            APIResponse<DecryptWeChatDataResponse> result = new APIResponse<DecryptWeChatDataResponse>()
            {
                Code = ApiReponseCode.Success,
                Message = ApiReponseCode.Success.GetDesc(),
                Data = new DecryptWeChatDataResponse()
            };
            //通过appid找到appsecret
            var miniConfig = await wxminiAppConfigRep.GetWxMiniAppConfig(request.MallId, request.AppId);
            if (miniConfig == null)
            {
                result.Code = ApiReponseCode.DataIsNull;
                result.Message = Code.ApiReponseCode.DataIsNull.GetDesc();
                return result;
            }

            var identityWx = new Dictionary<string, string>();
            try
            {
                identityWx = await WxminiHelper.GetWxminiOpenID(miniConfig.AppID, miniConfig.AppSecrect, request.Code);
            }
            catch (Exception ex)
            {
                result.Code = ApiReponseCode.Error;
                result.Message = ex.Message;
                return result;
            }
            string sessionKey = identityWx["session_key"];
            result.Data.DecryptData = AES_decrypt(request.EncryptedData, sessionKey, request.Iv);
            return result;
        }

        public static string AES_decrypt(String Input, string EncodingAESKey, string IvString)
        {
            byte[] Key;
            Key = Convert.FromBase64String(EncodingAESKey);
            byte[] Iv = Convert.FromBase64String(IvString);
            byte[] btmpMsg = Mallcoo.LiteApp.Business.Cryptography.AES_decrypt(Input, Iv, Key);
            string oriMsg = Encoding.UTF8.GetString(btmpMsg);
            return oriMsg;
        }
    }
}
