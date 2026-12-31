using Mc.CacheEntity;
using Mc.ClientUser.Service.ContractModel;
using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel.MiniProgram;
using Mc.Custom.ClientApp.Service.ContractModel.OpenAPI;
using Mc.Custom.ClientApp.Service.ContractModel.WeiXin;
using Mc.Custom.WeiXin;
using Mc.Custom.WeiXin.ContractModel;
using Senparc.Weixin.WxOpen.AdvancedAPIs.Sns;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostCore.Controllers
{
    public class MiniProgramController : BaseApiController
    {
        private WeiXinService weixinService = new WeiXinService();

        [HttpPost]
        public async Task<ResponseModel<string>> GetMiniProgramOpenID(GetMiniProgramOpenIDRequest request)
        {
            var appInfo = await GetMiniProgramAppInfo(request.MallID);
            var result = await SnsApi.JsCode2JsonAsync(appInfo.AppID, appInfo.AppSecret, request.Code);
            if (result.errcode == Senparc.Weixin.ReturnCode.请求成功)
            {
                // 缓存
                string redisKey = MiniProgramSession_CE.GetKey(MiniProgramCommon.GetRedisToken(request.MallID, result.openid));
                var redisModel = new MiniProgramSession_CE
                {
                    OpenID = result.openid,
                    SessionKey = result.session_key,
                    UnionID = result.unionid
                };
                // 添加缓存
                RedisServiceClient.CacheInstance.Set<MiniProgramSession_CE>(redisKey, redisModel, TimeSpan.FromHours(1));
                return new ResponseModel<string>
                {
                    Data = result.openid
                };
            }
            return new ResponseModel<string>
            {
                Code = 0,
                Message = result.errmsg
            };
        }

        [HttpPost]
        /// <summary>
        /// 获取用户卡券列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<WeiXinGetUserCardListResponse> GetUserCardList(MiniProgramGetUserCardListRequest request)
        {
            var result = new WeiXinGetUserCardListResponse();
            var userInfoResult = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserForOpenAsync(new GetUserForOpenRequest()
            {
                MallID = request.MallID,
                Mobile = request.Mobile
            });
            if (userInfoResult.Code == 1 && !string.IsNullOrEmpty(userInfoResult.Data.WXOPenID))
            {
                var wxAccessToken = await WeiXinCommon.GetAccessTokenAsync(request.MallID);
                var wxResult = await WeiXinCommon.GetUserCardList(wxAccessToken, userInfoResult.Data.WXOPenID);
                if (wxResult.errcode == Senparc.Weixin.ReturnCode.请求成功)
                {
                    result.Data = wxResult.card_list.Select(o => new WeiXinUserCardListItemModel(o.code, o.card_id)).ToList();
                }
                else
                {
                    result.Code = 0;
                    result.Message = $"{wxResult.errcode}{wxResult.errmsg}";
                }
            }
            return result;
        }

        [HttpPost]
        /// <summary>
        /// 获取开卡组件信息
        /// </summary>
        /// <returns></returns>
        public async Task<MiniProgramGetMemberCardActivateResponse> GetMemberCardActivate(MiniProgramGetMemberCardActivateRequest request)
        {
            var weixinMemberCardConfig = await weixinService.GetWeiXinMemberCardConfigAsync(request.MallID);
            if (weixinMemberCardConfig != null)
            {
                //URL参数解析
                var paramsString = weixinMemberCardConfig.url.Substring(weixinMemberCardConfig.url.IndexOf('?') + 1);
                paramsString = paramsString.Substring(0, paramsString.IndexOf('#'));
                var parameters = new Dictionary<string, string>();
                foreach (var item in paramsString.Split('&'))
                {
                    if (!string.IsNullOrEmpty(item))
                    {
                        var temp = item.Split('=');
                        parameters.Add(temp[0], temp[1]);
                    }
                }
                return new MiniProgramGetMemberCardActivateResponse()
                {
                    encrypt_card_id = HttpUtility.UrlDecode(parameters["encrypt_card_id"]),
                    biz = HttpUtility.UrlDecode(parameters["biz"]),
                    outer_str = "02"
                };
            }
            return null;
        }

        [HttpPost]
        public async Task<MiniProgramGetAddCardResponse> GetAddCard(MiniProgramGetAddCardRequest request)
        {
            var result = new MiniProgramGetAddCardResponse();
            var weixinMemberCardConfig = await weixinService.GetWeiXinMemberCardConfigAsync(request.MallID);
            var cardExt = await WeiXinCommon.GetAddCardCardExtAsync(request.MallID, weixinMemberCardConfig.card_id);
            result.Data = new AddCardModel()
            {
                cardId = weixinMemberCardConfig.card_id,
                cardExt = cardExt
            };
            return result;
        }

        public async Task<MiniProgramActivateMemberCardResponse> ActivateMemberCard(MiniProgramActivateMemberCardRequest request)
        {
            var result = new MiniProgramActivateMemberCardResponse();
            try
            {
                //WX-解密Code
                var wxAccessToken = await WeiXinCommon.GetAccessTokenAsync(request.MallID);
                string card_code = await WeiXin.WeiXinCommon.DecryptCode(wxAccessToken, request.encrypt_code);

                //获取开放平台参数
                string openApiAppID, openApiPublicKey, openApiPrivateKey;
                #region 开放平台授权参数
                var oauthConfig = await MallExtentionConfigService.GetMallExtentionConfig(new Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest
                {
                    MallID = request.MallID,
                    ConfigKey = WeiXinCommon.OpenAPIConfigKey
                });
                if (oauthConfig.Code == 0 || oauthConfig.Data == null || string.IsNullOrEmpty(oauthConfig.Data.ConfigValue))
                {
                    result.Code = 0;
                    result.Message = "商场未配置微信卡包";
                    return result;
                }
                var oauthConfigs = oauthConfig.Data.ConfigValue.Split('#');
                if (oauthConfigs.Length == 3)
                {
                    openApiAppID = oauthConfigs[0];
                    openApiPublicKey = oauthConfigs[1];
                    openApiPrivateKey = oauthConfigs[2];
                }
                else
                {
                    result.Code = 0;
                    result.Message = "商场微信卡包配置错误";
                    return result;
                }
                #endregion

                //MC-开卡
                var openMallCardResult = await McOpenApi.GetInstance.OpenUserMallCardByMallCardTypeIDV2<WeiXinOpenAPIOpenCardResponse>(request.Mobile, null, openApiAppID, openApiPublicKey, openApiPrivateKey, DataSource: Enum.MallcooOpenPlatform.OpenUserMallCardDataSource.MiniWeixin);
                //成功或已为会员
                if (openMallCardResult.Code == 1 || openMallCardResult.Code == 307)
                {
                    //MC-开卡信息提交成功
                    await Task.Delay(1000);
                    Entity.MallcooOpenPlatform.ContractModel.GetUserByMobileResult userInfo;
                    for (int i = 0; i < 3; i++)
                    {
                        //MC-获取会员信息
                        userInfo = await McOpenApi.GetInstance.GetUserByMobile(request.Mobile, openApiAppID, openApiPublicKey, openApiPrivateKey);
                        if (userInfo.Code == 1)
                        {
                            //WX-三次请求微信激活接口
                            Senparc.Weixin.Entities.WxJsonResult wxResult;
                            var weixinMemberCardConfig = await weixinService.GetWeiXinMemberCardConfigAsync(request.MallID);
                            for (int j = 0; j < 3; j++)
                            {
                                wxResult = await WeiXinCommon.ActivateMemberCard(wxAccessToken, userInfo.Data.MallCardNo, card_code, weixinMemberCardConfig.card_id, null, null, (int)userInfo.Data.Score, null, userInfo.Data.MallCardName, initBonusRecord: "积分同步", backgroundPicUrl: weixinMemberCardConfig.background_pic_urls[userInfo.Data.MallCardTypeID]);
                                if (wxResult.errcode == Senparc.Weixin.ReturnCode.请求成功)
                                {
                                    return result;
                                }
                                await Task.Delay(3000);
                            }
                            //throw new Exception("未启用微信激活");

                            result.Code = 0;
                            result.Message = "微信激活失败";
                            return result;
                        }
                        await Task.Delay(3000);
                    }
                }
                result.Code = 0;
                result.Message = openMallCardResult.Message;
                return result;
            }
            catch (Exception ex)
            {
                result.Code = -1;
                result.Message = ex.Message;
                return result;
            }
        }

        [HttpPost]
        public async Task<string> DecryptEncryptData(MiniProgramDecryptEncryptDataRequest request)
        {
            var sessionKey = await GetMiniProgramSessionKey(request.MallID, request.OpenID);
            if (string.IsNullOrEmpty(sessionKey))
            {
                return null;
            }
            return MiniProgramCommon.AES_decrypt(request.EncryptedData, sessionKey, request.Iv);
        }

        /// <summary>
        /// 通过openId获取SessionKey
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="openId"></param>
        /// <returns></returns>
        private async Task<string> GetMiniProgramSessionKey(long mallID, string openId)
        {
            string redisKey = MiniProgramSession_CE.GetKey(MiniProgramCommon.GetRedisToken(mallID, openId));
            var redisModel = await RedisServiceClient.CacheInstance.GetAsync<MiniProgramSession_CE>(redisKey);
            if (redisModel != null)
            {
                return redisModel.SessionKey;
            }
            return "";
        }

        /// <summary>
        /// 获取小程序AppID配置信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        private async Task<MiniProgramAppInfo> GetMiniProgramAppInfo(long mallID)
        {
            var result = new MiniProgramAppInfo();
            #region 开放平台授权参数
            var configData = await MallExtentionConfigService.GetMallExtentionConfig(new Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest
            {
                MallID = mallID,
                ConfigKey = MiniProgramCommon.AppInfoConfigKey
            });
            if (configData.Code == 1)
            {
                var configDatas = configData.Data.ConfigValue.Split('#');
                if (configDatas.Length == 2)
                {
                    result.AppID = configDatas[0];
                    result.AppSecret = configDatas[1];
                }

            }
            #endregion
            return result;
        }

        /// <summary>
        /// 小程序授权开卡接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<MiniProgramOpenUserMallCardResponse> OpenUserMallCard(MiniProgramOpenUserMallCardRequest request)
        {
            var result = new MiniProgramOpenUserMallCardResponse();
            var res = Mc.OPService.Client.APIClient.GetInstance.GetPhoneNumber(new Mc.OPService.ContractModel.WxMini.PhoneNunberAuthorRequest()
            {
                EncryptedData = request.EncryptedData,
                Iv = request.Iv,
                Code = request.Code,
                AppID = request.AppID,
                MallID = request.MallID
            });
            if (res.Code == Mc.OPService.Code.CodeEnum.Success)
            {
                //调用开卡
                string mobile = res.Data;
                string configKey = "MiniProgram_OpenAPI_OAuth";
                string appID = "";
                string publicKey = "";
                string privateKey = "";
                //使用新方法
                const string appName = "小程序授权开卡";
                var appInfo = await OpenPlatformService.GetAppInfo(request.MallID, appName);
                if (appInfo == null)
                {
                    #region 开放平台授权参数
                    var oauthConfig = await MallExtentionConfigService.GetMallExtentionConfig(new Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
                    {
                        MallID = request.MallID,
                        ConfigKey = configKey
                    });
                    if (oauthConfig.Code == 0)
                    {
                        result.Code = 0;
                        result.Message = "开放平台参数未配置";
                        return result;
                    }
                    else
                    {
                        var oauthConfigs = oauthConfig.Data.ConfigValue.Split('#');
                        if (oauthConfigs.Length == 3)
                        {
                            appID = oauthConfigs[0];
                            publicKey = oauthConfigs[1];
                            privateKey = oauthConfigs[2];
                        }
                    }
                    #endregion
                }
                else
                {
                    appID = appInfo.AppID;
                    publicKey = appInfo.PublicKey;
                    privateKey = appInfo.PrivateKey;
                }

                ///使用默认值 - 微信小程序
                if (!request.DataSource.HasValue)
                {
                    request.DataSource = Enum.MallcooOpenPlatform.OpenUserMallCardDataSource.MiniWeixin;
                }
                var openUserMallCardResult = await WeiXin.McOpenApi.GetInstance.OpenUserMallCardByMallCardTypeIDV2<OpenAPIOpenCardResponse>(mobile, null, appID, publicKey, privateKey, request.OpenID, request.DataSource);
                if (openUserMallCardResult.Code == 1 || openUserMallCardResult.Code == 307)
                {
                    result.Code = 1;
                    result.Data = openUserMallCardResult.Data.Ticket;
                }
                else
                {
                    result.Message = openUserMallCardResult.Message;
                }
            }
            else
            {
                result.Code = 0;
                result.Message = res.Message;
            }
            return result;
        }

    }
}
