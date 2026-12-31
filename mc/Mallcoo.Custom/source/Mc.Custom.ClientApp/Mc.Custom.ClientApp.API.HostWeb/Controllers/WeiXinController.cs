using Mc.CacheEntity;
using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.MiniProgram;
using Mc.Custom.ClientApp.Service.ContractModel.WeiXin;
using Mc.Custom.WeiXin;
using Mc.Custom.WeiXin.ContractModel;
using Newtonsoft.Json;
using Senparc.Weixin.WxOpen.AdvancedAPIs.Sns;
using Senparc.Weixin.WxOpen.Entities;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostCore.Controllers
{
    public class WeiXinController : BaseApiController
    {
        private WeiXinService weixinService = new WeiXinService();
        [HttpPost]
        public async Task<WeiXinMemberCardActivateUrlResponse> GetActivateUrl(WeiXinMemberCardActivateUrlRequest request)
        {
            //// 缓存处理
            //string redisKey = WeiXinMemberCardActivateUrl_CE.GetKey(request.MallID + "_" + request.card_id);
            //var redisModel = await redisCacheService.GetAsync<WeiXinMemberCardActivateUrl_CE>(redisKey);
            //if (redisModel == null)// 查数据库
            //{
            //    var responseModel = await weixinService.GetActivateUrlAsync(request);
            //    if (responseModel.Code != 1)
            //    {
            //        return responseModel;
            //    }
            //    // 添加缓存
            //    redisCacheService.Set<WeiXinMemberCardActivateUrl_CE>(redisKey, Mc.Util.ModelConverter.ConvertObject<WeiXinMemberCardActivateUrlModel, WeiXinMemberCardActivateUrl_CE>(responseModel.Data), TimeSpan.FromSeconds(5));
            //    return responseModel;
            //}
            //return new WeiXinMemberCardActivateUrlResponse { Data = Mc.Util.ModelConverter.ConvertObject<WeiXinMemberCardActivateUrl_CE, WeiXinMemberCardActivateUrlModel>(redisModel) };


            //无缓存
            var weixinMemberCardConfig = await GetWeiXinMemberCardConfigAsync(request.MallID, request.card_id);
            return new WeiXinMemberCardActivateUrlResponse()
            {
                Data = weixinMemberCardConfig
            };
        }

        /// <summary>
        /// 激活用户的会员卡
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<string>> Activate(WeiXinMemberCardActivateRequest request)
        {
            //WX-解密Code
            var wxAccessToken = await WeiXinCommon.GetAccessTokenAsync(request.MallID);
            string card_code = await WeiXin.WeiXinCommon.DecryptCode(wxAccessToken, request.encrypt_code);

            //WX-获取用户填写的开卡信息
            var memberCardActivateInfo = await WeiXin.WeiXinCommon.GetMemberCardActivateInfo(wxAccessToken, request.activate_ticket);
            var mobileEnumName = WeiXin.WeiXinEnumMemberCard_CommonField_NameType.USER_FORM_INFO_FLAG_MOBILE.GetName();
            string mobile = memberCardActivateInfo.info.GetCommonFieldValue(mobileEnumName);
            string userInfoString = null;
            var memberCardActivateConfig = await weixinService.GetWeiXinMemberCardActivateConfigAsync(request.MallID);
            if (memberCardActivateConfig != null)
            {
                List<string> userInfoList = new List<string>();
                //必填项
                if (memberCardActivateConfig.required_form != null && memberCardActivateConfig.required_form.common_field_dic != null)
                {
                    //必填微信格式化字段
                    foreach (var item in memberCardActivateConfig.required_form.common_field_dic)
                    {
                        if (item.Key != mobileEnumName)
                        {
                            var common_field_value = memberCardActivateInfo.info.GetCommonFieldValue(item.Key);
                            //转换方法：WeiXinService.WeiXinMemberCardActivateElementMappingConvert
                            var itemEnum = item.Key.GetWeiXinEnumMemberCard_CommonField_NameTypeEnum();
                            if (itemEnum.HasValue)
                            {
                                common_field_value = await weixinService.WeiXinMemberCardActivateElementMappingConvert(itemEnum.Value, common_field_value);
                            }
                            userInfoList.Add($"\"{item.Value}\":\"{common_field_value}\"");
                        }
                    }
                }
                if (userInfoList.Count > 0)
                {
                    userInfoString = $"{{{string.Join(",", userInfoList)}}}";
                }
            }

            //return new ResponseModel<string>() { Code = -39, Data = userInfoString, Message = "获取的开卡字段内容" };

            //获取开放平台参数
            var opApiConfig = await GetWeiXinCardBagOpenAPIConfig(request.MallID);
            if (opApiConfig == null)
            {
                return new ResponseModel<string>() { Code = 0, Message = "开放平台授权失败" };
            }

            //MC-开卡
            var openMallCardResult = await McOpenApi.GetInstance.OpenUserMallCardByMallCardTypeIDV2<WeiXinOpenAPIOpenCardResponse>(mobile, userInfoString, opApiConfig.AppID, opApiConfig.PublicKey, opApiConfig.PrivateKey, request.openid, Enum.MallcooOpenPlatform.OpenUserMallCardDataSource.WeixinCard);
            //成功或已为会员
            if (openMallCardResult.Code == 1 || openMallCardResult.Code == 307)
            {
                //MC-开卡信息提交成功
                await Task.Delay(1000);
                Entity.MallcooOpenPlatform.ContractModel.GetUserByMobileResult userInfo;
                for (int i = 0; i < 3; i++)
                {
                    //MC-获取会员信息
                    userInfo = await McOpenApi.GetInstance.GetUserByMobile(mobile, opApiConfig.AppID, opApiConfig.PublicKey, opApiConfig.PrivateKey);
                    if (userInfo.Code == 1)
                    {
                        //WX-三次请求微信激活接口
                        Senparc.Weixin.Entities.WxJsonResult wxResult;
                        for (int j = 0; j < 3; j++)
                        {
                            wxResult = await WeiXinCommon.ActivateMemberCard(wxAccessToken, userInfo.Data.MallCardNo, card_code, request.card_id, null, null, 0, null, null);
                            if (wxResult.errcode == Senparc.Weixin.ReturnCode.请求成功)
                            {
                                //获取微信开卡组件Url
                                var activateUrlResult = await Mc.Custom.Client.APIClient.GetInstance.GetWeiXinMemberCardActivateUrlAsync(new WeiXinMemberCardActivateUrlRequest() { MallID = request.MallID, card_id = request.card_id });
                                if (activateUrlResult.Code == 1 && activateUrlResult.Data != null)
                                {
                                    string background_pic_url = null;
                                    bool updateBonus = activateUrlResult.Data.supply_bonus;
                                    if (activateUrlResult.Data.background_pic_urls != null && activateUrlResult.Data.background_pic_urls.ContainsKey(userInfo.Data.MallCardTypeID))
                                    {
                                        background_pic_url = activateUrlResult.Data.background_pic_urls[userInfo.Data.MallCardTypeID];
                                    }
                                    if (background_pic_url != null || updateBonus)
                                    {
                                        //调用微信更新用户会员卡信息接口更新卡面及积分
                                        await WeiXinCommon.UpdateUserMemberCard(wxAccessToken, card_code, request.card_id, userInfo.Data, background_pic_url: background_pic_url, updateBonus: updateBonus, useLevel: activateUrlResult.Data.custom_field_level);
                                    }
                                    //返回登录跳转地址
                                    string loginUrl = $"https://{(Util.Config.EnvironmentType == "0" ? "m-t" : "m") }.mallcoo.cn/a/user/{request.MallID}/identity/verifytoken?ticket={openMallCardResult.Data.Ticket}&callbackurl1={HttpUtility.UrlEncode(activateUrlResult.Data.url)}&callbackurl2=";
                                    return new ResponseModel<string>() { Code = 1, Data = loginUrl };
                                }
                            }
                            await Task.Delay(3000);
                        }
                        return new ResponseModel<string>() { Code = 0, Message = "微信激活失败" };
                    }
                    await Task.Delay(3000);
                }
            }
            return new ResponseModel<string>() { Code = 0, Message = openMallCardResult.Message };
        }

        [HttpPost]
        public async Task<Service.ContractModel.ResponseModel<string>> UpdateWeiXinMemberCardInfo(WeiXinUserViewCardRequest request)
        {
            // 缓存处理
            string redisKey = WeiXinUserMemberCardUpdate_CE.GetKey(request.MallID + "_" + request.FromUserName);

            //默认30分钟间隔
            int redisTimeSpan = 30;
            #region 开放平台用户信息更新间隔参数
            var redisConfig = await MallExtentionConfigService.GetMallExtentionConfig(new Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest
            {
                MallID = request.MallID,
                ConfigKey = WeiXinCommon.RedisCacheTimeConfig
            });
            if (redisConfig.Code == 1)
            {
                int.TryParse(redisConfig.Data.ConfigValue, out redisTimeSpan);
            }
            #endregion

            var redisModel = default(WeiXinUserMemberCardUpdate_CE);
            if (redisTimeSpan != 0)
            {
                redisModel = await RedisServiceClient.CacheInstance.GetAsync<WeiXinUserMemberCardUpdate_CE>(redisKey);
            }
            if (redisModel == null || redisModel.LastUpdateTime < DateTime.Now.AddMinutes(0 - redisTimeSpan))// 更新
            {
                //接收消息订阅转发的内容并更新微信会员卡信息
                var wxAccessToken = await WeiXinCommon.GetAccessTokenAsync(request.MallID);
                string mobile = await WeiXinCommon.GetWeiXinMemberCardActivateCommonFieldAsync(WeiXinEnumMemberCard_CommonField_NameType.USER_FORM_INFO_FLAG_MOBILE, wxAccessToken, request.UserCardCode, request.CardId);
                if (string.IsNullOrEmpty(mobile))
                {
                    return new ResponseModel<string>()
                    {
                        Code = 0,
                        Message = "会员卡未激活或取不到手机号"
                    };
                }

                var appid = "";
                var publicKey = "";
                var privateKey = "";
                #region 开放平台授权参数
                var oauthConfig = await MallExtentionConfigService.GetMallExtentionConfig(new Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest
                {
                    MallID = request.MallID,
                    ConfigKey = WeiXinCommon.OpenAPIConfigKey
                });
                if (oauthConfig.Code == 0)
                {
                    return new ResponseModel<string>
                    {
                        Code = 0,
                        Message = "开放平台未授权"
                    };
                }
                var oauthConfigs = oauthConfig.Data.ConfigValue.Split('#');
                if (oauthConfigs.Length == 3)
                {
                    appid = oauthConfigs[0];
                    publicKey = oauthConfigs[1];
                    privateKey = oauthConfigs[2];
                }
                #endregion
                //var mallUserInfo = await McOpenApi.GetInstance.GetUserByMobile(mobile, appid, publicKey, privateKey);
                var mallUserInfo = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest()
                {
                    MallID = request.MallID,
                    Mobile = mobile
                });
                ////日志
                //Mc.Util.LocalLog.GetInstance.LogInfo(JsonConvert.SerializeObject(mallUserInfo));
                if (mallUserInfo.Code == 1)
                {
                    Senparc.Weixin.Entities.WxJsonResult wxUpdateJsonResult;

                    //读取配置决定调用激活还是调用更新
                    var updateTypeConfig = await MallExtentionConfigService.GetMallExtentionConfig(new Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest
                    {
                        MallID = request.MallID,
                        ConfigKey = WeiXinCommon.UserMemberCardUpdateTypeConfigKey
                    });

                    //取保存在微信的卡样url
                    var weixinMemberCardConfig = await GetWeiXinMemberCardConfigAsync(request.MallID, request.CardId);
                    string background_pic_url = weixinMemberCardConfig.background_pic_url;
                    if (weixinMemberCardConfig != null && weixinMemberCardConfig.background_pic_urls != null && weixinMemberCardConfig.background_pic_urls.ContainsKey(mallUserInfo.Data.CardTypeID.Value))
                    {
                        background_pic_url = weixinMemberCardConfig.background_pic_urls[mallUserInfo.Data.CardTypeID.Value];
                    }
                    //使用更新会员卡接口
                    wxUpdateJsonResult = await WeiXinCommon.UpdateUserMemberCard(wxAccessToken, request.UserCardCode, request.CardId, new Entity.MallcooOpenPlatform.User.UserInfo()
                    {
                        Score = mallUserInfo.Data.Bonus,
                        MallCardTypeID = mallUserInfo.Data.CardTypeID.Value,
                        MallCardName = mallUserInfo.Data.CardTitle
                    }, background_pic_url, updateBonus: weixinMemberCardConfig.supply_bonus, useLevel: weixinMemberCardConfig.custom_field_level);
                    if (wxUpdateJsonResult.errcode == Senparc.Weixin.ReturnCode.请求成功)
                    {
                        //商场配置信息是否为仅通常更新会员信息（不更新会员卡号）
                        if (updateTypeConfig.Code == 1 && updateTypeConfig.Data.ConfigValue == "Update")
                        {
                            //无额外操作
                        }
                        else
                        {
                            //默认操作
                            //获取用户微信会员卡信息
                            var wxUserInfo = await WeiXinCommon.GetUserMemberCard(wxAccessToken, request.UserCardCode, request.CardId);
                            if (wxUserInfo.errcode == Senparc.Weixin.ReturnCode.请求成功)
                            {
                                if (!wxUserInfo.membership_number.Equals(mallUserInfo.Data.CardNo))
                                {
                                    //使用激活会员卡接口更新会员卡号
                                    wxUpdateJsonResult = await WeiXinCommon.ActivateMemberCard(wxAccessToken, mallUserInfo.Data.CardNo, request.UserCardCode, request.CardId, initCustomFieldValue1: mallUserInfo.Data.CardTitle, useLevel: weixinMemberCardConfig.custom_field_level);
                                    if (wxUpdateJsonResult.errcode != Senparc.Weixin.ReturnCode.请求成功)
                                    {
                                        //微信激活方式更新会员信息失败
                                        return new ResponseModel<string>()
                                        {
                                            Code = 0,
                                            Message = "激活方式更新错误：" + wxUpdateJsonResult.errmsg
                                        };
                                    }
                                }
                            }
                        }
                        ////日志
                        //Mc.Util.LocalLog.GetInstance.LogInfo(JsonConvert.SerializeObject(updateUserMemberCardResult));

                        //缓存时间大于0就写入缓存
                        if (redisTimeSpan > 0)
                        {
                            // 添加缓存
                            if (redisTimeSpan > 0)
                            {
                                RedisServiceClient.CacheInstance.Set<WeiXinUserMemberCardUpdate_CE>(redisKey, new WeiXinUserMemberCardUpdate_CE()
                                {
                                    wxopenid = request.FromUserName,
                                    LastUpdateTime = DateTime.Now
                                }, TimeSpan.FromMinutes(redisTimeSpan));
                            }
                        }
                    }
                    else
                    {
                        //微信更新会员信息失败
                        return new ResponseModel<string>()
                        {
                            Code = 0,
                            Message = wxUpdateJsonResult.errmsg
                        };
                    }
                }
                else
                {
                    //获取用户信息失败
                    return new ResponseModel<string>()
                    {
                        Code = 0,
                        Message = mallUserInfo.Message
                    };
                }
            }
            //无需更新
            return new ResponseModel<string>()
            {

            };


        }

        public async Task<WeiXinMemberCardConfigModel> GetWeiXinMemberCardConfigAsync(long mallID, string card_id)
        {
            WeiXinMemberCardConfigModel result = null;
            // 缓存处理
            string redisKey = WeiXinMemberCardActivateUrl_CE.GetKey(mallID + "_" + card_id);
            var redisModel = await RedisServiceClient.CacheInstance.GetAsync<WeiXinMemberCardActivateUrl_CE>(redisKey);
            if (redisModel == null)// 查数据库
            {
                result = await weixinService.GetWeiXinMemberCardConfigAsync(mallID, card_id);
                if (result != null)
                {
                    // 添加缓存 5分钟
                    RedisServiceClient.CacheInstance.Set<WeiXinMemberCardActivateUrl_CE>(redisKey, Mc.Util.ModelConverter.ConvertObject<WeiXinMemberCardConfigModel, WeiXinMemberCardActivateUrl_CE>(result), TimeSpan.FromMinutes(5));
                }
            }
            else
            {
                result = Mc.Util.ModelConverter.ConvertObject<WeiXinMemberCardActivateUrl_CE, WeiXinMemberCardConfigModel>(redisModel);
            }
            return result;
            ////无缓存
            //return await weixinService.GetWeiXinMemberCardConfigAsync(mallID, card_id);

        }

        [HttpPost]
        public async Task<WeiXinGetUserCardListResponse> GetUserCardList(MiniProgramOpenUserMallCardRequest request)
        {
            var result = new WeiXinGetUserCardListResponse() { Code = 0 };
            var getMobileResult = Mc.OPService.Client.APIClient.GetInstance.GetPhoneNumber(new Mc.OPService.ContractModel.WxMini.PhoneNunberAuthorRequest()
            {
                EncryptedData = request.EncryptedData,
                Iv = request.Iv,
                Code = request.Code,
                AppID = request.AppID,
                MallID = request.MallID
            });
            if (getMobileResult.Code == OPService.Code.CodeEnum.Success)
            {
                var userResult = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new ClientUser.Service.ContractModel.UserGetRequest { MallID = request.MallID, Mobile = getMobileResult.Data });
                if (userResult.Code == 1)
                {
                    if (!string.IsNullOrEmpty(userResult.Data.OpenID))
                    {
                        //通过OpenID获取用户卡券列表
                        result = await GetUserCardList(request.MallID, userResult.Data.OpenID);
                    }
                }
                else
                {
                    result.Message = userResult.Message;
                }
            }
            else
            {
                result.Message = $"{getMobileResult.Code}{getMobileResult.Message}";
            }
            return result;
        }

        /// <summary>
        /// 获取用户卡券列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<WeiXinGetUserCardListResponse> GetUserCardList(long mallID, string openid)
        {
            var result = new WeiXinGetUserCardListResponse();
            var wxAccessToken = await WeiXinCommon.GetAccessTokenAsync(mallID);
            var wxResult = await WeiXinCommon.GetUserCardList(wxAccessToken, openid);
            if (wxResult.errcode == Senparc.Weixin.ReturnCode.请求成功)
            {
                result.Data = wxResult.card_list.Select(o => new WeiXinUserCardListItemModel(o.code, o.card_id)).ToList();
            }
            else
            {
                result.Code = 0;
                result.Message = $"{wxResult.errcode}{wxResult.errmsg}";
            }
            return result;
        }

        //public async Task GetMallWeiXinName(long mallID)
        //{
        //    await weixinService.GetWeiXinName(mallID);
        //}

        public string AES_decrypt(string encryptedDataStr, string session_key, string iv)
        {
            RijndaelManaged rijalg = new RijndaelManaged();
            //-----------------      
            //设置 cipher 格式 AES-128-CBC      

            rijalg.KeySize = 128;

            rijalg.Padding = PaddingMode.PKCS7;
            rijalg.Mode = CipherMode.CBC;

            rijalg.Key = Convert.FromBase64String(session_key);
            rijalg.IV = Convert.FromBase64String(iv);


            byte[] encryptedData = Convert.FromBase64String(encryptedDataStr);
            //解密      
            ICryptoTransform decryptor = rijalg.CreateDecryptor(rijalg.Key, rijalg.IV);

            string result;

            using (MemoryStream msDecrypt = new MemoryStream(encryptedData))
            {
                using (CryptoStream csDecrypt = new CryptoStream(msDecrypt, decryptor, CryptoStreamMode.Read))
                {
                    using (StreamReader srDecrypt = new StreamReader(csDecrypt))
                    {

                        result = srDecrypt.ReadToEnd();
                    }
                }
            }

            return result;
        }

        /// <summary>
        /// 获取小程序openid及session_key
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<string>> GetMiniProgramOpenID(MiniProgramLoginRequest request)
        {
            #region 开放平台授权参数
            var oauthConfig = await MallExtentionConfigService.GetMallExtentionConfig(new Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest
            {
                MallID = request.MallID,
                ConfigKey = "MiniProgram_AppInfo_WXCardBag"
            });
            if (oauthConfig.Code == 0)
            {
                return new ResponseModel<string>
                {
                    Code = 0,
                    Message = "小程序AppID与AppSecret未配置"
                };
            }
            var oauthConfigs = oauthConfig.Data.ConfigValue.Split('#');
            if (oauthConfigs.Length != 2)
            {
                return new ResponseModel<string>
                {
                    Code = 0,
                    Message = "小程序AppID与AppSecret配置不正确"
                };
            }
            #endregion

            var appid = oauthConfigs[0];
            var appSecret = oauthConfigs[1];
            var result = await SnsApi.JsCode2JsonAsync(appid, appSecret, request.Code);
            if (result.errcode == Senparc.Weixin.ReturnCode.请求成功)
            {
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

        /// <summary>
        /// 获取小程序openid及session_key
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<string>> GetMiniProgramSessionKey(MiniProgramLoginRequest request)
        {
            #region 开放平台授权参数
            var oauthConfig = await MallExtentionConfigService.GetMallExtentionConfig(new Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest
            {
                MallID = request.MallID,
                ConfigKey = "MiniProgram_AppInfo"
            });
            if (oauthConfig.Code == 0)
            {
                return new ResponseModel<string>
                {
                    Code = 0,
                    Message = "小程序AppID与AppSecret未配置"
                };
            }
            var oauthConfigs = oauthConfig.Data.ConfigValue.Split('#');
            if (oauthConfigs.Length != 2)
            {
                return new ResponseModel<string>
                {
                    Code = 0,
                    Message = "小程序AppID与AppSecret配置不正确"
                };
            }
            #endregion

            var appid = oauthConfigs[0];
            var appSecret = oauthConfigs[1];
            var result = await SnsApi.JsCode2JsonAsync(appid, appSecret, request.Code);
            if (result.errcode == Senparc.Weixin.ReturnCode.请求成功)
            {
                // 缓存
                string redisKey = MiniProgramSession_CE.GetKey(request.MallID + "-" + Guid.NewGuid());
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
                    Data = redisKey
                };
            }
            return new ResponseModel<string>
            {
                Code = 0,
                Message = result.errmsg
            };
        }



        /// <summary>
        /// 根据手机号码开卡
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<string>> MiniProgramOpenCard(MiniProgramOpenCardRequest request)
        {
            // 解密获取手机号
            var redisModel = await RedisServiceClient.CacheInstance.GetAsync<MiniProgramSession_CE>(request.SessionKey);
            if (redisModel == null)
            {
                return new ResponseModel<string>
                {
                    Code = 0,
                    Message = "登陆信息已失效"
                };
            }
            var decodeData = Senparc.Weixin.WxOpen.Helpers.EncryptHelper.DecodeEncryptedData(redisModel.SessionKey, request.EencryptedData, request.Iv);

            var mobileObj = Newtonsoft.Json.JsonConvert.DeserializeObject<DecodedPhoneNumber>(decodeData);
            var mobile = mobileObj.phoneNumber;
            if (!string.IsNullOrEmpty(mobile))
            {
                var appid = "";
                var publicKey = "";
                var privateKey = "";
                #region 开放平台授权参数
                var oauthConfig = await MallExtentionConfigService.GetMallExtentionConfig(new Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest
                {
                    MallID = request.MallID,
                    ConfigKey = "MiniProgram_OpenAPI_OAuth"
                });
                if (oauthConfig.Code == 0)
                {
                    return new ResponseModel<string>
                    {
                        Code = 0,
                        Message = "开放平台未授权"
                    };
                }
                var oauthConfigs = oauthConfig.Data.ConfigValue.Split('#');
                if (oauthConfigs.Length == 3)
                {
                    appid = oauthConfigs[0];
                    publicKey = oauthConfigs[1];
                    privateKey = oauthConfigs[2];
                }
                #endregion
                var res = await McOpenApi.GetInstance.OpenUserMallCardByMallCardTypeIDV2<WeiXinOpenAPIOpenCardResponse>(mobile, null, appid, publicKey, privateKey, request.OpenID);
                if (res.Code == 1 || res.Code == 307 || res.Code == 407)
                {

                    //var callbackUrl = string.Format("https://m{5}.mallcoo.cn/a/open/user/v2/oauth/AutoLogin?AppID={0}&PublicKey={1}&CallbackUrl={2}&TraceID={3}&Ticket={4}",
                    //  appid, publicKey, HttpUtility.UrlEncode(request.RedirectUrl), Guid.NewGuid(), res.Data.Ticket, Util.Config.EnvironmentType == "0" ? "-t" : "");
                    var callbackUrl = string.Format("https://m{0}.mallcoo.cn/a/user/{1}/identity/verifytoken?ticket={2}&callbackurl1={3}&callbackurl2={3}&mng_homeUrl={3}",
                       Util.Config.EnvironmentType == "0" ? "-t" : "", request.MallID, res.Data.Ticket, HttpUtility.UrlEncode(request.RedirectUrl));
                    return new ResponseModel<string>
                    {
                        Code = 1,
                        Data = callbackUrl
                    };
                }
                return new ResponseModel<string>
                {
                    Code = 0,
                    Message = res.Message
                };
            }
            return new ResponseModel<string>
            {
                Code = 0,
                Message = "出现异常," + decodeData
            };
        }

        [HttpPost]
        public async Task<ResponseModel<string>> GetWeiXinQR(OPService.ContractModel.MPConfigRequest request)
        {
            var res = await Mc.OPService.Client.APIClient.GetInstance.GetPerQrCodeForMallAsync(new OPService.ContractModel.MPConfigRequest()
            {
                MallID = request.MallID
            });

            if (res != null && res.Code == Mc.OPService.Code.CodeEnum.Success && res.Data != null)
            {
                return new ResponseModel<string>()
                {
                    Data = res.Data
                };
            }
            return new ResponseModel<string>()
            {
                Code = 0,
                Message = "获取二维码失败"
            };
        }

        /// <summary>
        /// 获取微信扩展配置信息的开放平台信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        private async Task<WeixinCardBagOpenAPIConfig> GetWeiXinCardBagOpenAPIConfig(long mallID)
        {
            WeixinCardBagOpenAPIConfig result = null;

            #region 开放平台授权参数
            var oauthConfig = await Custom.Client.APIClient.GetInstance.GetMallExtentionConfigAsync(new Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest
            {
                MallID = mallID,
                ConfigKey = WeiXinCommon.OpenAPIConfigKey
            });
            if (oauthConfig.Code == 0)
            {
                return null;
            }
            var oauthConfigs = oauthConfig.Data.ConfigValue.Split('#');
            if (oauthConfigs.Length == 3)
            {
                result = new WeixinCardBagOpenAPIConfig
                {
                    AppID = oauthConfigs[0],
                    PublicKey = oauthConfigs[1],
                    PrivateKey = oauthConfigs[2]
                };
            }
            #endregion

            return result;
        }


        //[HttpPost]
        //public async Task<string> GetAccessToken(dynamic request)
        //{
        //    if (Util.Config.EnvironmentType == "0")
        //    {
        //        return await WeiXinCommon.GetAccessTokenAsync(request);
        //    }
        //    return null;
        //}

    }
}
