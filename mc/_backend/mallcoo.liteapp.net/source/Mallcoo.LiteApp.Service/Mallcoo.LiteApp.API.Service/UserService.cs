using Jd.ACES;
using Jd.Api;
using Jd.Api.Request;
using Jd.Api.Response;
using Mallcoo.LiteApp.Business;
using Mallcoo.LiteApp.Business.Ioc;
using Mallcoo.LiteApp.Code;
using Mallcoo.LiteApp.Service.ContractModel;
using Mallcoo.LiteApp.Service.ContractModel.DTO;
using Mallcoo.LiteApp.Service.ContractModel.DTO.User.Model;
using Mallcoo.LiteApp.Service.ContractModel.DTO.User.Params;
using Mallcoo.LiteApp.Service.Repository;
using Mallcoo.LiteApp.WechatEnity;
using Microsoft.Extensions.DependencyInjection;
using System.Text;

namespace Mallcoo.LiteApp.API.Service
{
    [DependencyIoc(typeof(UserService))]
    public class UserService
    {
        private WxMiniAppConfigRepository wxminiAppConfigRep = GlobalAppContext.ServiceProvider.GetRequiredService<WxMiniAppConfigRepository>();

        private JdMiniAppConfigRepository jdMiniAppConfigRep = GlobalAppContext.ServiceProvider.GetRequiredService<JdMiniAppConfigRepository>();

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
            }
            catch (Exception ex)
            {
                result.Code = ApiReponseCode.Error;
                result.Message = ex.Message;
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


        #region 京东小程序
        /// <summary>
        /// 获取授权Token
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<APIResponse<JdMiniIdentityModel>> GetJdMiniIdentity(JdMiniIdentityRequest request) {

            APIResponse<JdMiniIdentityModel> result = new APIResponse<JdMiniIdentityModel>();
            if (request.MallId < 1 || string.IsNullOrEmpty(request.AppId))
            {
                result.Code = Code.ApiReponseCode.ParameterError;
                result.Message = Code.ApiReponseCode.ParameterError.GetDesc();
                return result;
            }
            var miniConfig = await jdMiniAppConfigRep.GetJdMiniAppConfig(request.MallId, request.AppId);
            if (miniConfig == null)
            {
                result.Code = ApiReponseCode.DataIsNull;
                result.Message = Code.ApiReponseCode.DataIsNull.GetDesc();
                return result;
            }
            //进行查询小程序的openid
            try
            {
                var identityjd = await JdMiniHelper.GetAccessToken(miniConfig.AppID, miniConfig.AppSecrect, request.AuthCode);
                result.Code = ApiReponseCode.Success;
                result.Data = new JdMiniIdentityModel()
                {
                    AccessToken = identityjd["access_token"],
                    OpenId = identityjd["open_id"],
                    XId = identityjd["xid"]
                };
                return result;
            }
            catch (Exception ex)
            {
                result.Code = ApiReponseCode.Error;
                result.Message = ex.Message;
                return result;
            }
          
        }

        /// <summary>
        /// 获取手机号
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        /// <exception cref="RuntimeException"></exception>
        public async Task<APIResponse<JdMiniMobileModel>> GetJdMiniMobile(JdMiniIdentityRequest request) {
            APIResponse<JdMiniMobileModel> result = new APIResponse<JdMiniMobileModel>();
            if (request.MallId < 1 || string.IsNullOrEmpty(request.AppId))
            {
                result.Code = Code.ApiReponseCode.ParameterError;
                result.Message = Code.ApiReponseCode.ParameterError.GetDesc();
                return result;
            }
            var miniConfig = await jdMiniAppConfigRep.GetJdMiniAppConfig(request.MallId, request.AppId);
            if (miniConfig == null)
            {
                result.Code = ApiReponseCode.DataIsNull;
                result.Message = Code.ApiReponseCode.DataIsNull.GetDesc();
                return result;
            }
            //进行查询小程序的openid
            try
            {
                var identityjd = await JdMiniHelper.GetAccessToken(miniConfig.AppID, miniConfig.AppSecrect, request.AuthCode);
                result.Code = ApiReponseCode.Success;
                result.Data = new JdMiniMobileModel()
                {
                    AccessToken = identityjd["access_token"],
                    OpenId = identityjd["open_id"],
                    XId = identityjd["xid"]
                };
                try
                {
                    IJdClient client = new DefaultJdClient("https://api.jd.com/routerjson", miniConfig.AppID, miniConfig.AppSecrect, result.Data.AccessToken);
                    JdaGetMobileByTokenRequest req = new JdaGetMobileByTokenRequest();
                    req.appId = miniConfig.AppID;
                    JdaGetMobileByTokenResponse response = client.Execute(req);
                    try
                    {
                        if (response.returnType.code == 0)
                        {
                            TDEClient tdeClient = TDEClient.GetInstance("https://api.jd.com/routerjson", miniConfig.AppID, miniConfig.AppSecrect, result.Data.AccessToken);
                            string ciphertext = response.returnType.data.mobile;
                            result.Data.Mobile = tdeClient.DecryptString(ciphertext);
                        }
                        else {
                            result.Code = ApiReponseCode.Error;
                            result.Message = response.returnType.message;
                            return result;
                        }
                        
                    }
                    catch (Exception)
                    {

                        result.Code = ApiReponseCode.Error;
                        result.Message ="获取手机号失败";
                        return result;
                    }
                    
                    return result;
                }
                catch (Exception)
                {
                    result.Code = ApiReponseCode.Error;
                    result.Message = "";
                    return result;
                }
            }
            catch (Exception ex)
            {
                result.Code = ApiReponseCode.Error;
                result.Message = ex.Message;
                return result;
            }         
        }
        #endregion
    }
}
