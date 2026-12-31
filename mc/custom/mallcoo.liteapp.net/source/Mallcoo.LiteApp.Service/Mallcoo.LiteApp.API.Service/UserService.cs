using Mallcoo.LiteApp.Business;
using Mallcoo.LiteApp.Business.Ioc;
using Mallcoo.LiteApp.Business.UserRiskControlClient;
using Mallcoo.LiteApp.Code;
using Mallcoo.LiteApp.Service.ContractModel;
using Mallcoo.LiteApp.Service.ContractModel.DTO;
using Mallcoo.LiteApp.Service.Repository;
using Mallcoo.LiteApp.WechatEnity;
using Microsoft.Extensions.DependencyInjection;
using NLog;
using System.Text;

namespace Mallcoo.LiteApp.API.Service
{
    [DependencyIoc(typeof(UserService))]
    public class UserService
    {
        private WxMiniAppConfigRepository wxminiAppConfigRep = GlobalAppContext.ServiceProvider.GetRequiredService<WxMiniAppConfigRepository>();
        static Log _log = new Mallcoo.LiteApp.Business.Log(nameof(UserService));
        /// <summary>
        /// 获取小程序身份信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<APIResponse<WxMiniIdentityModel>> GetWxMiniIdentity(WxMiniIdentityRequest request)
        {

            APIResponse<WxMiniIdentityModel> result = new APIResponse<WxMiniIdentityModel>();
            if (request.MallId < 1 || string.IsNullOrEmpty(request.AppId))
            {
                result.Code = Code.ApiReponseCode.ParameterError;
                result.Message = Code.ApiReponseCode.ParameterError.GetDesc();
                return result;
            }
            var miniConfig = await wxminiAppConfigRep.GetWxMiniAppConfig(request.MallId, request.AppId);
            if (miniConfig == null)
            {
                result.Code = ApiReponseCode.DataIsNull;
                result.Message = Code.ApiReponseCode.DataIsNull.GetDesc();
                return result;
            }
            //进行查询小程序的openid
            result.Data = new WxMiniIdentityModel();
            string openid = string.Empty;
            //var identityWx = new Tuple<string, string>("", "");
            var identityWx = new Dictionary<string, string>();
            try
            {
                identityWx = await WxminiHelper.GetWxminiOpenID(miniConfig.AppID, miniConfig.AppSecrect, request.AuthCode);
                _log.Info("GetWxminiOpenID成功：" + Newtonsoft.Json.JsonConvert.SerializeObject(identityWx));
            }
            catch (Exception ex)
            {
                result.Code = ApiReponseCode.Error;
                result.Message = ex.Message;
                _log.Error(ex, "GetWxminiOpenID异常：" + Newtonsoft.Json.JsonConvert.SerializeObject(request));
                return result;
            }
            result.Code = ApiReponseCode.Success;
            result.Data = new WxMiniIdentityModel()
            {
                OpenId = identityWx["openid"],
                UnionId = identityWx["unionid"]
            };
            return result;
        }

        /// <summary>
        /// 通过wx.login和getuserinfo的opentype获取用户的相关信息（包括unionid）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<APIResponse<WxMinUserInfoModel>> GetWxMinUserInfo(WxMinUserInfoRequest request)
        {

            APIResponse<WxMinUserInfoModel> result = new APIResponse<WxMinUserInfoModel>();
            if (request.MallId < 1 || string.IsNullOrEmpty(request.AppId))
            {
                result.Code = Code.ApiReponseCode.ParameterError;
                result.Message = Code.ApiReponseCode.ParameterError.GetDesc();
                return result;
            }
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

            //进行解密
            try
            {
                string userinfoString = AES_decrypt(request.EncryptedData, sessionKey, request.Iv);
                var userinfo = Newtonsoft.Json.JsonConvert.DeserializeObject<MiniUserInfo>(userinfoString);
                result.Code = ApiReponseCode.Success;
                result.Data = new WxMinUserInfoModel()
                {
                    AvatarUrl = userinfo.avatarUrl,
                    City = userinfo.avatarUrl,
                    Country = userinfo.country,
                    Gender = userinfo.gender,
                    NickName = userinfo.nickName,
                    OpenId = userinfo.openId,
                    Province = userinfo.province,
                    UnionId = userinfo.unionId
                };
            }
            catch (Exception ex)
            {
                result.Code = ApiReponseCode.Fail;
                result.Message = "用户信息获取失败";

            }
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
