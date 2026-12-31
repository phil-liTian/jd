using Mallcoo.Liteapp.Intercept.Filter;
using Mallcoo.LiteApp.Business;
using Mallcoo.LiteApp.Business.UserRiskControlClient;
using Mallcoo.LiteApp.Business.UserRiskControlClient.Model;
using Mallcoo.LiteApp.Business.UserRiskControlClient.Request;
using Mallcoo.LiteApp.ClientApp.WebSite.Core;
using Mallcoo.LiteApp.ClientApp.WebSite.Models;
using Mallcoo.LiteApp.ClientApp.WebSite.Util;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Service.ContractModel;
using Mc.Common.Service.ContractModel;
using Mc.Mall.Code;
using Mc.Mall.Enum;
using Mc.Mall.Service.ContractModel;
using Mc.Mobile.API.Util.Filters;
using Mc.OPService.ContractModel.WxMini;
using Mc.Util;
using Microsoft.AspNetCore.Mvc;

namespace Mallcoo.LiteApp.ClientApp.WebSite.Area.API
{

    [Route("api/identitys")]
    [Mallcoo.LiteApp.ClientApp.WebSite.Filters.ExceptionFilterAttibute]
    public class IdentitysController : ApiControllerBase
    {
        private readonly ApolloConfigForPassportService _apolloConfigForPassportService;

        public IdentitysController(ApolloConfigForPassportService apolloConfigForPassportService)
        {
            _apolloConfigForPassportService = apolloConfigForPassportService;
        }

        [HttpPost]
        [Route("Login")]
        public async Task<UserRegisterAndLoginResponse> Login(UserRegisterAndLoginRequest request)
        {
            UserRegisterAndLoginResponse result = new UserRegisterAndLoginResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            if (request.MallID <= 0)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            request.Mobile = AutoCorrectMobile(request.Mobile);

            //微信openid
            if (!string.IsNullOrWhiteSpace(request.WeChatOpenID) && request.WeChatOpenID.ToLower() == "null")
            {
                request.WeChatOpenID = "";
            }
            //// 微信OpenId存在，则校验OpenId是否有效
            //if (!string.IsNullOrWhiteSpace(request.WeChatOpenID))
            //{
            //    var isValidOpenId = await IsValidOpenIdAsync(request.WeChatOpenID, request.MallID);
            //    if (!isValidOpenId)
            //    {
            //        result.Code = CodeEnum.ParamsError.GetValue();
            //        result.Message = CodeEnum.ParamsError.GetDesc();
            //        return result;
            //    }
            //}
            //小程序openid
            if (!string.IsNullOrWhiteSpace(request.WeChatMiniProgramOpenID) && request.WeChatMiniProgramOpenID.ToLower() == "null")
            {
                request.WeChatMiniProgramOpenID = "";
            }

            #region 是否需要图形验证码
            if (!string.IsNullOrWhiteSpace(request.Keyword) && !string.IsNullOrWhiteSpace(request.GraphicVCode))
            {
                //是否需要图形验证码
                var resVC = await CheckService(request.MallID, request.Keyword, request.Scene, request.GraphicType, request.GraphicVCode);
                if (resVC.Code != CodeEnum.Success.GetValue())
                {
                    result.Code = resVC.Code;
                    result.Message = resVC.Message;
                    return result;
                }
            }
            #endregion

            #region 验证短信验证码
            //验证短信验证码
            if (!string.IsNullOrWhiteSpace(request.VCode))
            {
                VerSMSCodeRequest reqSMSCode = new VerSMSCodeRequest()
                {
                    MallID = request.MallID,
                    Mobile = request.Mobile,
                    SMSType = SMSType.Register,
                    VCode = request.VCode
                };
                var resCC = await _CheckCode(reqSMSCode);
                if (resCC.Code != CodeEnum.Success.GetValue())
                {
                    result.Code = resCC.Code;
                    result.Message = resCC.Message;
                    return result;
                }
            }
            #endregion

            //获取手机号
            if (!string.IsNullOrWhiteSpace(request.EncryptedData) && !string.IsNullOrWhiteSpace(request.Iv))
            {
                Mc.OPService.ContractModel.WxMini.PhoneNunberAuthorRequest reqPN = new Mc.OPService.ContractModel.WxMini.PhoneNunberAuthorRequest()
                {
                    MallID = request.MallID,
                    AppID = request.AppID,
                    Code = request.Code,
                    EncryptedData = request.EncryptedData,
                    Iv = request.Iv
                };
                var resPN = await Mc.OPService.Client.APIClient.GetInstance.GetPhoneNumberExtAsync(reqPN);
                if (resPN.Code != Mc.OPService.Code.CodeEnum.Success)
                {
                    result.Code = -1;
                    result.Message = resPN.Message;
                    return result;
                }
                request.InternationalMobileCode = resPN.Data.CountryCode;
                request.Mobile = resPN.Data.PurePhoneNumber;
            }

            #region 国际手机号区号
            //国际手机号区号
            GetMallConfigRequest reqMallConfig = new GetMallConfigRequest()
            {
                MallID = request.MallID
            };
            var resMallConfig = Mc.Mall.Client.APIClient.GetInstance.GetMallConfig(reqMallConfig);
            bool isInternationalMobileCode = false;
            List<long> internationalMobileCodeIDList = new List<long>();
            if (resMallConfig.Code == CodeEnum.Success.GetValue())
            {
                isInternationalMobileCode = resMallConfig.Data.IsInternationalMobileNumber;
                internationalMobileCodeIDList = resMallConfig.Data.InternationalMobileIDList;
            }

            //如果支持国际手机号区号，则根据IDlist获取国际手机号区号List
            //从微信授权登录处如果拿出手机号对应区号如果不在接口获取的该商场支持地区范围内时，提示提示：暂不支持该地区手机号登录/注册
            if (isInternationalMobileCode)
            {
                GetInterMobileCodeRequest reqIMC = new GetInterMobileCodeRequest()
                {
                    IDList = internationalMobileCodeIDList
                };
                var resIMC = Mc.Mall.Client.APIClient.GetInstance.GetInterMobileCodeSynchronize(reqIMC);
                if (resIMC.Code == 1 && resIMC.Data != null)
                {
                    List<InternationalMobileCodeModel> imcList = resIMC.Data;
                    List<InternationalMobileCodeModel> imcModelList = imcList.Where(t => t.Code == request.InternationalMobileCode).ToList();
                    if (imcModelList == null || imcModelList.Count <= 0)
                    {
                        result.Code = CodeEnum.DataIsNull.GetValue();
                        result.Message = CodeEnum.DataIsNull.GetDesc();
                        return result;
                    }
                }
            }
            #endregion

            #region GetUser
            //是否是有mobile的user
            bool isMobileUser = false;
            long mobileUserID = 0;
            if (!string.IsNullOrWhiteSpace(request.Mobile))
            {
                UserGetRequest reqUser = new UserGetRequest()
                {
                    MallID = request.MallID,
                    Mobile = request.Mobile
                };
                var user = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(reqUser); //userBusiness.Get(request.MallID, request.Mobile);
                if (user != null && user.Data != null && user.Data.ID > 0)
                {
                    mobileUserID = user.Data.ID;
                    isMobileUser = true;
                }
            }

            //是否是有WeChat openid的user
            bool isWeChatUser = false;
            long wechatUserID = 0;
            string wechatMobile = null;
            if (!string.IsNullOrWhiteSpace(request.WeChatOpenID))
            {
                GetUserSNSInfoRequest reqWeChat = new GetUserSNSInfoRequest()
                {
                    MallID = request.MallID,
                    OpenID = request.WeChatOpenID,
                    SNSType = SNSType.WeiXin
                };
                var userWeChat = Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserSNSInfo(reqWeChat);
                if (userWeChat != null && userWeChat.Data != null && userWeChat.Data.UserID > 0)
                {
                    wechatUserID = userWeChat.Data.UserID;
                    isWeChatUser = true;

                    UserGetRequest reqUser = new UserGetRequest()
                    {
                        MallID = request.MallID,
                        UID = wechatUserID
                    };
                    var user = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(reqUser);
                    if (user != null && user.Data != null && !string.IsNullOrWhiteSpace(user.Data.Mobile))
                    {
                        wechatMobile = user.Data.Mobile;
                    }
                }
            }

            //是否有小程序 openid的user
            bool isWeChatMiniProgramOpenIDUser = false;
            long weChatMiniProgramUserID = 0;
            if (!string.IsNullOrWhiteSpace(request.WeChatMiniProgramOpenID))
            {
                GetUserSNSInfoRequest reqWeChatMNP = new GetUserSNSInfoRequest()
                {
                    MallID = request.MallID,
                    OpenID = request.WeChatMiniProgramOpenID,
                    SNSType = SNSType.WeChatMiniProgram
                };
                var userWeChatMNP = Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserSNSInfo(reqWeChatMNP);
                if (userWeChatMNP != null && userWeChatMNP.Data != null && userWeChatMNP.Data.UserID > 0)
                {
                    weChatMiniProgramUserID = userWeChatMNP.Data.UserID;
                    isWeChatMiniProgramOpenIDUser = true;
                }
            }
            #endregion

            #region PostUser
            //if (!string.IsNullOrWhiteSpace(request.Mobile))
            //{
            //    if (!isMobileUser && isWeChatUser)
            //    {
            //        UserPostRequestV2 reqUser = new UserPostRequestV2()
            //        {
            //            UserPostCModel = new UserPostCModel()
            //            {
            //                MallID = request.MallID,
            //                SNSType = SNSType.WeChatMiniProgram,
            //                OpenID = request.WeChatMiniProgramOpenID,
            //                ID = wechatUserID
            //            }
            //        };
            //        var resUser = Mc.ClientUser.Service.Client.APIClient.GetInstance.PostUser(reqUser);
            //        if (resUser.Code != CodeEnum.Success.GetValue())
            //        {
            //            result.Code = resUser.Code;
            //            result.Message = resUser.Message;
            //            return result;
            //        }
            //    }
            //}
            //else
            //{
            //已经存在一个有 openid 但没有手机号的user（完善手机号）
            //没有手机号user、并且没有openid user，创建user
            //if ((!isMobileUser && isWeChatUser) || (!isMobileUser && !isWeChatUser))
            var isGetMobileUserAgain = false;
            var isGetWeChatUserAgain = false;
            if (((!isMobileUser && isWeChatUser) || (!isMobileUser && !isWeChatUser)))
            {
                if (string.IsNullOrWhiteSpace(request.Mobile) && wechatUserID == 0)
                {
                    //WXLoginRequest reqWX = new WXLoginRequest()
                    //{
                    //    MallID = request.MallID,
                    //    OauthID = request.WeChatOpenID,
                    //};
                    //var resWX = Mc.ClientUser.Service.Client.APIClient.GetInstance.LoginWX(reqWX);
                    //if (resWX.Code != CodeEnum.Success.GetValue())
                    //{
                    //    result.Code = resWX.Code;
                    //    result.Message = resWX.Message;
                    //    return result;
                    //}
                }
                else
                {

                    string reqUserMobile = null;
                    if (!string.IsNullOrWhiteSpace(wechatMobile))
                    {
                        reqUserMobile = wechatMobile;
                    }
                    else
                    {
                        reqUserMobile = request.Mobile;
                    }
                    UserPostRequestV2 reqUser = new UserPostRequestV2()
                    {
                        UserPostCModel = new UserPostCModel()
                        {
                            MallID = request.MallID,
                            SNSType = SNSType.WeiXin,
                            OpenID = request.WeChatOpenID,
                            Mobile = reqUserMobile,
                            ID = wechatUserID,
                        }
                    };
                    var resUser = Mc.ClientUser.Service.Client.APIClient.GetInstance.PostUser(reqUser);
                    if (resUser.Code != CodeEnum.Success.GetValue())
                    {
                        result.Code = resUser.Code;
                        result.Message = resUser.Message;
                        return result;
                    }
                    isGetMobileUserAgain = true;
                    isGetWeChatUserAgain = true;
                }
            }

            //已经存在一个有手机号但没有openid 的user（完善openid）|| (!isMobileUser && !isWeChatUser)
            if (isMobileUser && !isWeChatUser)
            {
                UserPostRequestV2 reqUser = new UserPostRequestV2()
                {
                    UserPostCModel = new UserPostCModel()
                    {
                        MallID = request.MallID,
                        SNSType = SNSType.WeiXin,
                        OpenID = request.WeChatOpenID,
                        Mobile = request.Mobile,
                        ID = mobileUserID,
                    }
                };
                var resUser = Mc.ClientUser.Service.Client.APIClient.GetInstance.PostUser(reqUser);
                if (resUser.Code != CodeEnum.Success.GetValue())
                {
                    result.Code = resUser.Code;
                    result.Message = resUser.Message;
                    return result;
                }
                isGetMobileUserAgain = true;
            }

            //是否是有mobile的user 
            if (isGetMobileUserAgain)
            {
                UserGetRequest reqUser = new UserGetRequest()
                {
                    MallID = request.MallID,
                    Mobile = request.Mobile
                };
                var user = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(reqUser); //userBusiness.Get(request.MallID, request.Mobile);
                if (user != null && user.Data != null && user.Data.ID > 0)
                {
                    mobileUserID = user.Data.ID;
                    isMobileUser = true;
                }
            }

            //是否是有WeChat openid的user
            if (isGetWeChatUserAgain)
            {
                GetUserSNSInfoRequest reqWeChat = new GetUserSNSInfoRequest()
                {
                    MallID = request.MallID,
                    OpenID = request.WeChatOpenID,
                    SNSType = SNSType.WeiXin
                };
                var userWeChat = Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserSNSInfo(reqWeChat);
                if (userWeChat != null && userWeChat.Data != null && userWeChat.Data.UserID > 0)
                {
                    wechatUserID = userWeChat.Data.UserID;
                    isWeChatUser = true;
                }
            }

            //已存在一个有手机号 但 没有小程序Openid 的user（完善小程序openid）
            if (isMobileUser && !isWeChatMiniProgramOpenIDUser)
            {
                //string reqUserMobile = null;
                //if (!string.IsNullOrWhiteSpace(wechatMobile))
                //{
                //    reqUserMobile = wechatMobile;
                //}
                //else
                //{
                //    reqUserMobile = request.Mobile;
                //}
                UserPostRequestV2 reqUser = new UserPostRequestV2()
                {
                    UserPostCModel = new UserPostCModel()
                    {
                        MallID = request.MallID,
                        SNSType = SNSType.WeChatMiniProgram,
                        OpenID = request.WeChatMiniProgramOpenID,
                        Mobile = request.Mobile,
                        ID = mobileUserID,
                    }
                };
                var resUser = Mc.ClientUser.Service.Client.APIClient.GetInstance.PostUser(reqUser);
                if (resUser.Code != CodeEnum.Success.GetValue())
                {
                    result.Code = resUser.Code;
                    result.Message = resUser.Message;
                    return result;
                }
            }

            //已存在一个有微信openid user 但 没有小程序Openid 的user（完善小程序openid）
            if (isWeChatUser && !isWeChatMiniProgramOpenIDUser)
            {
                UserPostRequestV2 reqUser = new UserPostRequestV2()
                {
                    UserPostCModel = new UserPostCModel()
                    {
                        MallID = request.MallID,
                        SNSType = SNSType.WeChatMiniProgram,
                        OpenID = request.WeChatMiniProgramOpenID,
                        //Mobile = request.Mobile,
                        ID = wechatUserID,
                    }
                };
                ////TODO
                //if (string.IsNullOrEmpty(wechatMobile))
                //{
                //    reqUser.UserPostCModel.Mobile = request.Mobile;
                //    reqUser.UserPostCModel.ID = mobileUserID;
                //    wechatMobile = request.Mobile;
                //}
                var resUser = Mc.ClientUser.Service.Client.APIClient.GetInstance.PostUser(reqUser);
                if (resUser.Code != CodeEnum.Success.GetValue())
                {
                    result.Code = resUser.Code;
                    result.Message = resUser.Message;
                    return result;
                }
            }
            //}
            #endregion

            #region MergeUser
            //手机号user一个，openid user一个（合并openid user 到有mobile user上）
            if (isMobileUser && isWeChatUser && (mobileUserID != wechatUserID) && string.IsNullOrWhiteSpace(wechatMobile))
            {
                //合并用户
                Mc.ClientUser.Service.ContractModel.UserMergeRequest reqMerge = new Mc.ClientUser.Service.ContractModel.UserMergeRequest()
                {
                    MallID = request.MallID,
                    Mobile = request.Mobile,
                    OauthID = request.WeChatOpenID,
                    SNSType = SNSType.WeiXin
                };
                var resMerge = Mc.ClientUser.Service.Client.APIClient.GetInstance.UserMerge(reqMerge);
                if (resMerge.Code != CodeEnum.Success.GetValue())
                {
                    result.Code = resMerge.Code;
                    result.Message = resMerge.Message;
                    return result;
                }
                Mc.ClientUser.Service.ContractModel.UserMergeRequest reqMergeMNP = new Mc.ClientUser.Service.ContractModel.UserMergeRequest()
                {
                    MallID = request.MallID,
                    Mobile = request.Mobile,
                    OauthID = request.WeChatMiniProgramOpenID,
                    SNSType = SNSType.WeChatMiniProgram
                };
                var resMergeMNP = Mc.ClientUser.Service.Client.APIClient.GetInstance.UserMerge(reqMergeMNP);
                if (resMergeMNP.Code != CodeEnum.Success.GetValue())
                {
                    result.Code = resMergeMNP.Code;
                    result.Message = resMergeMNP.Message;
                    return result;
                }
            }
            #endregion

            #region Login
            //登录
            Mc.ClientUser.Service.ContractModel.LoginForThirdRequest reqLogin = new Mc.ClientUser.Service.ContractModel.LoginForThirdRequest()
            {
                MallID = request.MallID,
                //Mobile = request.Mobile,
                OpenID = request.WeChatMiniProgramOpenID,
                SNSType = SNSType.WeChatMiniProgram
            };
            var resLogin = await Mc.ClientUser.Service.Client.APIClient.GetInstance.LoginForThirdAsync(reqLogin);
            if (resLogin.Code != CodeEnum.Success.GetValue())
            {
                result.Code = resLogin.Code;
                result.Message = resLogin.Message;
                return result;
            }
            result.Data = ModelConverter.ConvertObject<UserLoginCModel, UserRegisterAndLoginCModel>(resLogin.Data);
            #endregion

            #region GetUser
            UserGetRequest reqUserLogin = new UserGetRequest()
            {
                MallID = request.MallID,
                UID = resLogin.Data.UID
            };
            var resUserLogin = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(reqUserLogin);
            if (resUserLogin.Code == CodeEnum.Success.GetValue() && resUserLogin.Data != null)
            {
                result.Data.NickName = resUserLogin.Data.NickName;
                result.Data.Avatar = resUserLogin.Data.Avatar;
            }
            #endregion
            return result;
        }

        /// <summary>
        /// 获取小程序AppID（优先使用参数请求体中的AppID，否则从refer-url中解析）
        /// </summary>
        /// <param name="appId"></param>
        /// <returns>微信小程序AppID</returns>
        private string GetMiniAppID(string appId)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(appId))
                {
                    return appId;
                }

                //var pathAndQuery = Request?.Headers?.Referrer?.PathAndQuery;
                string referUrl = Request?.Headers.Referer;
                var pathAndQuery = string.Empty;
                if (!string.IsNullOrWhiteSpace(referUrl))
                {
                    pathAndQuery = new Uri(referUrl)?.PathAndQuery;
                }
                if (!string.IsNullOrWhiteSpace(pathAndQuery) && pathAndQuery.StartsWith("/wx"))
                {
                    var pathArr = pathAndQuery.Split(new char[] { '/' }, StringSplitOptions.RemoveEmptyEntries);
                    if (pathArr != null && pathArr.Length > 1)
                    {
                        appId = pathArr.FirstOrDefault(x => x.StartsWith("wx"));
                    }
                }
                return appId;
            }
            catch (Exception)
            {
                return appId;
            }
        }

        [HttpPost]
        [Route("LoginV2")]
        public async Task<UserRegisterAndLoginResponse> LoginV2(UserRegisterAndLoginRequest request)
        {
            UserRegisterAndLoginResponse result = new UserRegisterAndLoginResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            result.Code = -1;
            if (request.MallID <= 0)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            request.Mobile = AutoCorrectMobile(request.Mobile);
            //微信openid
            if (!string.IsNullOrWhiteSpace(request.WeChatOpenID) && request.WeChatOpenID.ToLower() == "null")
            {
                request.WeChatOpenID = "";
            }
            //// 微信OpenId存在，则校验OpenId是否有效
            //if (!string.IsNullOrWhiteSpace(request.WeChatOpenID))
            //{
            //    var isValidOpenId = await IsValidOpenIdAsync(request.WeChatOpenID, request.MallID);
            //    if (!isValidOpenId)
            //    {
            //        result.Code = CodeEnum.ParamsError.GetValue();
            //        result.Message = CodeEnum.ParamsError.GetDesc();
            //        return result;
            //    }
            //}
            //小程序openid
            if (!string.IsNullOrWhiteSpace(request.WeChatMiniProgramOpenID) && request.WeChatMiniProgramOpenID.ToLower() == "null")
            {
                request.WeChatMiniProgramOpenID = "";
            }

            #region 是否是有WeChat openid的user
            //是否是有WeChat openid的user
            bool isWeChatUser = false;
            long wechatUserID = 0;
            if (!string.IsNullOrWhiteSpace(request.WeChatOpenID))
            {
                GetUserSNSInfoRequest reqWeChat = new GetUserSNSInfoRequest()
                {
                    MallID = request.MallID,
                    OpenID = request.WeChatOpenID,
                    SNSType = SNSType.WeiXin
                };
                var userWeChat = Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserSNSInfo(reqWeChat);
                if (userWeChat != null && userWeChat.Data != null && userWeChat.Data.UserID > 0)
                {
                    wechatUserID = userWeChat.Data.UserID;
                    isWeChatUser = true;

                    UserPostRequestV2 reqPost = new UserPostRequestV2()
                    {
                        UserPostCModel = new UserPostCModel()
                        {
                            MallID = request.MallID,
                            SNSType = SNSType.WeChatMiniProgram,
                            OpenID = request.WeChatMiniProgramOpenID,
                            Mobile = request.Mobile,
                            ID = wechatUserID,
                            DataSource = DataSource.MiniWeixin,
                        }
                    };
                    var resPost = Mc.ClientUser.Service.Client.APIClient.GetInstance.PostUser(reqPost);
                    if (resPost != null)
                    {
                        var resLogin = await _login(request.MallID, request.WeChatMiniProgramOpenID, false, true, request.WeChatOpenID
                            , false, request.Mobile, wechatUserID);
                        if (resLogin != null && (resLogin.Code != 328))
                        {
                            result = resLogin;
                            return result;
                        }
                    }
                }
            }
            #endregion

            #region 是否需要图形验证码
            //if (!string.IsNullOrWhiteSpace(request.Keyword) && !string.IsNullOrWhiteSpace(request.GraphicVCode))
            //{
            //    //是否需要图形验证码
            //    var resVC = await CheckService(request.MallID, request.Keyword, request.Scene, request.GraphicType, request.GraphicVCode);
            //    if (resVC.Code != CodeEnum.Success.GetValue())
            //    {
            //        result.Code = resVC.Code;
            //        result.Message = resVC.Message;
            //        return result;
            //    }
            //}
            #endregion

            #region 验证短信验证码
            //验证短信验证码
            if (!string.IsNullOrWhiteSpace(request.VCode))
            {
                VerSMSCodeRequest reqSMSCode = new VerSMSCodeRequest()
                {
                    MallID = request.MallID,
                    Mobile = request.Mobile,
                    SMSType = SMSType.Register,
                    VCode = request.VCode
                };
                var resCC = await _CheckCode(reqSMSCode);
                if (resCC.Code != CodeEnum.Success.GetValue())
                {
                    result.Code = resCC.Code;
                    result.Message = resCC.Message;
                    return result;
                }
            }
            #endregion

            #region 获取手机号
            //获取手机号
            if (!string.IsNullOrWhiteSpace(request.EncryptedData) && !string.IsNullOrWhiteSpace(request.Iv))
            {
                Mc.OPService.ContractModel.WxMini.PhoneNunberAuthorRequest reqPN = new Mc.OPService.ContractModel.WxMini.PhoneNunberAuthorRequest()
                {
                    MallID = request.MallID,
                    AppID = request.AppID,
                    Code = request.Code,
                    EncryptedData = request.EncryptedData,
                    Iv = request.Iv
                };
                var resPN = await Mc.OPService.Client.APIClient.GetInstance.GetPhoneNumberExtAsync(reqPN);
                if (resPN.Code != Mc.OPService.Code.CodeEnum.Success)
                {
                    result.Code = -1;
                    result.Message = resPN.Message;
                    return result;
                }
                request.InternationalMobileCode = resPN.Data.CountryCode;
                request.Mobile = resPN.Data.PurePhoneNumber;
            }
            #endregion

            #region 国际手机号区号
            //国际手机号区号
            GetMallConfigRequest reqMallConfig = new GetMallConfigRequest()
            {
                MallID = request.MallID
            };
            var resMallConfig = Mc.Mall.Client.APIClient.GetInstance.GetMallConfig(reqMallConfig);
            bool isInternationalMobileCode = false;
            List<long> internationalMobileCodeIDList = new List<long>();
            if (resMallConfig.Code == CodeEnum.Success.GetValue())
            {
                isInternationalMobileCode = resMallConfig.Data.IsInternationalMobileNumber;
                internationalMobileCodeIDList = resMallConfig.Data.InternationalMobileIDList;
            }

            //如果支持国际手机号区号，则根据IDlist获取国际手机号区号List
            //从微信授权登录处如果拿出手机号对应区号如果不在接口获取的该商场支持地区范围内时，提示提示：暂不支持该地区手机号登录/注册
            if (isInternationalMobileCode)
            {
                GetInterMobileCodeRequest reqIMC = new GetInterMobileCodeRequest()
                {
                    IDList = internationalMobileCodeIDList
                };
                var resIMC = Mc.Mall.Client.APIClient.GetInstance.GetInterMobileCodeSynchronize(reqIMC);
                if (resIMC.Code == 1 && resIMC.Data != null)
                {
                    List<InternationalMobileCodeModel> imcList = resIMC.Data;
                    List<InternationalMobileCodeModel> imcModelList = imcList.Where(t => t.Code == request.InternationalMobileCode).ToList();
                    if (imcModelList == null || imcModelList.Count <= 0)
                    {
                        result.Code = CodeEnum.DataIsNull.GetValue();
                        result.Message = CodeEnum.DataIsNull.GetDesc();
                        return result;
                    }
                }
            }
            #endregion

            #region 是否是有mobile的user
            //是否是有mobile的user
            bool isMobileUser = false;
            long mobileUserID = 0;
            if (!string.IsNullOrWhiteSpace(request.Mobile))
            {
                UserGetRequest reqUser = new UserGetRequest()
                {
                    MallID = request.MallID,
                    Mobile = request.Mobile
                };
                var user = Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUser(reqUser);
                if (user != null && user.Data != null && user.Data.ID > 0)
                {
                    mobileUserID = user.Data.ID;
                    isMobileUser = true;
                    result = await _login(request.MallID, request.WeChatMiniProgramOpenID, true, false, request.WeChatOpenID, true, request.Mobile, 0);
                    return result;
                }
                else
                {
                    _postUser(request.MallID, "", request.Mobile, mobileUserID, request.WeChatMiniProgramOpenID, request.AppID);
                    result = await _login(request.MallID, request.WeChatMiniProgramOpenID, false, false, request.WeChatOpenID, true, request.Mobile, mobileUserID);
                    return result;
                }
            }
            #endregion

            #region PostUser
            //如果有手机号用户，但是该用户没有wxopenid，完善wxopenid和wxMNPopenid
            //如果有手机号用户，该用户有wxopenid1,更换当前获取的wxopenid2至wxopenid1,完善wxMNPopenid
            //如果没有手机号用户，创建mobile、wxopenid、wxMNPopenid

            //var isGetMobileUserAgain = false;
            //var isGetWeChatUserAgain = false;
            //if (((!isMobileUser && isWeChatUser) || (!isMobileUser && !isWeChatUser)))
            //{
            //    if (string.IsNullOrWhiteSpace(request.Mobile) && wechatUserID == 0)
            //    {
            //    }
            //    else
            //    {
            //        UserPostRequestV2 reqUser = new UserPostRequestV2()
            //        {
            //            UserPostCModel = new UserPostCModel()
            //            {
            //                MallID = request.MallID,
            //                SNSType = SNSType.WeiXin,
            //                OpenID = request.WeChatOpenID,
            //                Mobile = request.Mobile,
            //                ID = wechatUserID,
            //                DataSource = DataSource.MiniWeixin
            //            }
            //        };
            //        var resUser = Mc.ClientUser.Service.Client.APIClient.GetInstance.PostUser(reqUser);
            //        if (resUser.Code != CodeEnum.Success.GetValue())
            //        {
            //            result.Code = resUser.Code;
            //            result.Message = resUser.Message;
            //            return result;
            //        }
            //        isGetMobileUserAgain = true;
            //        isGetWeChatUserAgain = true;
            //    }

            //}

            ////已经存在一个有手机号但没有openid 的user（完善openid）|| (!isMobileUser && !isWeChatUser)
            //if (isMobileUser && !isWeChatUser)
            //{
            //    UserPostRequestV2 reqUser = new UserPostRequestV2()
            //    {
            //        UserPostCModel = new UserPostCModel()
            //        {
            //            MallID = request.MallID,
            //            SNSType = SNSType.WeiXin,
            //            OpenID = request.WeChatOpenID,
            //            Mobile = request.Mobile,
            //            ID = mobileUserID,
            //            DataSource = DataSource.MiniWeixin
            //        }
            //    };
            //    var resUser = Mc.ClientUser.Service.Client.APIClient.GetInstance.PostUser(reqUser);
            //    if (resUser.Code != CodeEnum.Success.GetValue())
            //    {
            //        result.Code = resUser.Code;
            //        result.Message = resUser.Message;
            //        return result;
            //    }
            //    isGetMobileUserAgain = true;
            //}

            ////是否是有mobile的user 
            //if (isGetMobileUserAgain)
            //{
            //    UserGetRequest reqUser = new UserGetRequest()
            //    {
            //        MallID = request.MallID,
            //        Mobile = request.Mobile
            //    };
            //    var user = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(reqUser); //userBusiness.Get(request.MallID, request.Mobile);
            //    if (user != null && user.Data != null && user.Data.ID > 0)
            //    {
            //        mobileUserID = user.Data.ID;
            //        isMobileUser = true;
            //    }
            //}

            ////是否是有WeChat openid的user
            //if (isGetWeChatUserAgain)
            //{
            //    GetUserSNSInfoRequest reqWeChat = new GetUserSNSInfoRequest()
            //    {
            //        MallID = request.MallID,
            //        OpenID = request.WeChatOpenID,
            //        SNSType = SNSType.WeiXin
            //    };
            //    var userWeChat = Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserSNSInfo(reqWeChat);
            //    if (userWeChat != null && userWeChat.Data != null && userWeChat.Data.UserID > 0)
            //    {
            //        wechatUserID = userWeChat.Data.UserID;
            //        isWeChatUser = true;
            //    }
            //}

            ////已存在一个有手机号 但 没有小程序Openid 的user（完善小程序openid）
            //if (isMobileUser && !isWeChatMiniProgramOpenIDUser)
            //{
            //    UserPostRequestV2 reqUser = new UserPostRequestV2()
            //    {
            //        UserPostCModel = new UserPostCModel()
            //        {
            //            MallID = request.MallID,
            //            SNSType = SNSType.WeChatMiniProgram,
            //            OpenID = request.WeChatMiniProgramOpenID,
            //            Mobile = request.Mobile,
            //            ID = mobileUserID,
            //            DataSource = DataSource.MiniWeixin
            //        }
            //    };
            //    var resUser = Mc.ClientUser.Service.Client.APIClient.GetInstance.PostUser(reqUser);
            //    if (resUser.Code != CodeEnum.Success.GetValue())
            //    {
            //        result.Code = resUser.Code;
            //        result.Message = resUser.Message;
            //        return result;
            //    }
            //}

            ////已存在一个有微信openid user 但 没有小程序Openid 的user（完善小程序openid）
            //if (isWeChatUser && !isWeChatMiniProgramOpenIDUser)
            //{
            //    UserPostRequestV2 reqUser = new UserPostRequestV2()
            //    {
            //        UserPostCModel = new UserPostCModel()
            //        {
            //            MallID = request.MallID,
            //            SNSType = SNSType.WeChatMiniProgram,
            //            OpenID = request.WeChatMiniProgramOpenID,
            //            //Mobile = request.Mobile,
            //            ID = wechatUserID,
            //            DataSource = DataSource.MiniWeixin
            //        }
            //    };
            //    var resUser = Mc.ClientUser.Service.Client.APIClient.GetInstance.PostUser(reqUser);
            //    if (resUser.Code != CodeEnum.Success.GetValue())
            //    {
            //        result.Code = resUser.Code;
            //        result.Message = resUser.Message;
            //        return result;
            //    }
            //}
            ////}
            //#endregion

            //#region MergeUser
            ////手机号user一个，openid user一个（合并openid user 到有mobile user上）
            //if (isMobileUser && isWeChatUser && (mobileUserID != wechatUserID))
            //{
            //    //合并用户
            //    UserMergeRequest reqMerge = new UserMergeRequest()
            //    {
            //        MallID = request.MallID,
            //        Mobile = request.Mobile,
            //        OauthID = request.WeChatOpenID,
            //        SNSType = SNSType.WeiXin
            //    };
            //    var resMerge = await Mc.ClientUser.Service.Client.APIClient.GetInstance.UserMergeAsync(reqMerge);
            //    if (resMerge.Code != CodeEnum.Success.GetValue())
            //    {
            //        result.Code = resMerge.Code;
            //        result.Message = resMerge.Message;
            //        return result;
            //    }
            //}
            #endregion

            return result;
        }

        public async Task<UserRegisterAndLoginResponse> _login(long mid, string wxMNPOpendid, bool isMNP, bool isMNPLoginForThird, string wxOpenid, bool isWX, string mobile, long uid)
        {
            UserRegisterAndLoginResponse result = new UserRegisterAndLoginResponse();
            result.Data = new UserRegisterAndLoginCModel();

            #region Login
            UserLoginCModelResponse resLogin = new UserLoginCModelResponse();
            //登录
            if (isMNP)
            {
                //Mc.ClientUser.Service.ContractModel.LoginForThirdRequest reqLogin = new Mc.ClientUser.Service.ContractModel.LoginForThirdRequest()
                //{
                //    MallID = mid,
                //    Mobile = mobile,
                //    OpenID = wxMNPOpendid,
                //    SNSType = SNSType.WeChatMiniProgram
                //};
                UserLoginCModelRequest reqLogin = new UserLoginCModelRequest()
                {
                    MallID = mid,
                    Mobile = mobile,
                    OauthID = wxMNPOpendid,
                    SNSType = SNSType.WeChatMiniProgram,
                };
                resLogin = Mc.ClientUser.Service.Client.APIClient.GetInstance.Login(reqLogin);
                if (resLogin.Code != CodeEnum.Success.GetValue())
                {
                    result.Code = resLogin.Code;
                    result.Message = resLogin.Message;
                    return result;
                }
            }
            if (isWX)
            {
                UserLoginCModelRequest reqLogin = new UserLoginCModelRequest()
                {
                    MallID = mid,
                    Mobile = mobile,
                    OauthID = wxOpenid,
                    SNSType = SNSType.WeiXin,
                };
                resLogin = Mc.ClientUser.Service.Client.APIClient.GetInstance.Login(reqLogin);
                if (resLogin.Code != CodeEnum.Success.GetValue())
                {
                    result.Code = resLogin.Code;
                    result.Message = resLogin.Message;
                    return result;
                }
            }
            if (isMNPLoginForThird)
            {
                Mc.ClientUser.Service.ContractModel.LoginForThirdRequest reqLogin = new Mc.ClientUser.Service.ContractModel.LoginForThirdRequest()
                {
                    MallID = mid,
                    //Mobile = mobile,
                    OpenID = wxMNPOpendid,
                    SNSType = SNSType.WeChatMiniProgram

                };
                resLogin = Mc.ClientUser.Service.Client.APIClient.GetInstance.LoginForThird(reqLogin);
                if (resLogin.Code != CodeEnum.Success.GetValue())
                {
                    result.Code = resLogin.Code;
                    result.Message = resLogin.Message;
                    return result;
                }
            }
            if (resLogin.Data != null)
            {
                result.Data = ModelConverter.ConvertObject<UserLoginCModel, UserRegisterAndLoginCModel>(resLogin.Data);
            }
            #endregion

            #region GetUser
            var userID = uid > 0 ? uid : resLogin.Data.UID;
            UserGetRequest reqUserLogin = new UserGetRequest()
            {
                MallID = mid,
                UID = userID
            };
            var resUserLogin = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(reqUserLogin);
            if (resUserLogin.Code == CodeEnum.Success.GetValue() && resUserLogin.Data != null)
            {
                result.Data.NickName = resUserLogin.Data.NickName;
                result.Data.Avatar = resUserLogin.Data.Avatar;
                result.Data.Mobile = resUserLogin.Data.Mobile;
            }
            #endregion

            return result;
        }

        public Models.ResponseModel _postUser(long mid, string wxOpenid, string mobile, long uid, string mnpOpenid, string appId)
        {
            Models.ResponseModel result = new Models.ResponseModel();
            if (!string.IsNullOrWhiteSpace(wxOpenid))
            {
                UserPostRequestV2 reqUser = new UserPostRequestV2()
                {
                    UserPostCModel = new UserPostCModel()
                    {
                        MallID = mid,
                        SNSType = SNSType.WeiXin,
                        OpenID = wxOpenid,
                        Mobile = mobile,
                        ID = uid,
                        DataSource = DataSource.Weixin,
                    }
                };
                var resUser = Mc.ClientUser.Service.Client.APIClient.GetInstance.PostUser(reqUser);
                if (resUser.Code != CodeEnum.Success.GetValue())
                {
                    result.Code = resUser.Code;
                    result.Message = resUser.Message;
                    return result;
                }
            }
            if (!string.IsNullOrWhiteSpace(mnpOpenid))
            {
                UserPostRequestV2 reqUser = new UserPostRequestV2()
                {
                    UserPostCModel = new UserPostCModel()
                    {
                        MallID = mid,
                        SNSType = SNSType.WeChatMiniProgram,
                        OpenID = mnpOpenid,
                        Mobile = mobile,
                        ID = uid,
                        DataSource = DataSource.MiniWeixin,
                    }
                };
                var resUser = Mc.ClientUser.Service.Client.APIClient.GetInstance.PostUser(reqUser);
                if (resUser.Code != CodeEnum.Success.GetValue())
                {
                    result.Code = resUser.Code;
                    result.Message = resUser.Message;
                    return result;
                }
            }

            return result;
        }

        [HttpPost]
        [Route("LoginV3")]
        //[Intercept]
        public async Task<UserRegisterAndLoginResponse> LoginV3(UserRegisterAndLoginRequest request)
        {
            if (!await InterceptUtil.Check(Request, request.MallID))
            {
                return new UserRegisterAndLoginResponse { Code = -1, Message = "接口已下线" };
            }
            #region 用户拦截-初始化参数
            InterceptRequest interceptRequest = new InterceptRequest()
            {
                mallId = request.MallID,
                snsType = request.SNSType.GetValue(),
                mobile = request.Mobile,
            };
            #endregion
            UserRegisterAndLoginResponse result = new UserRegisterAndLoginResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            result.Code = -1;
            if (request.MallID <= 0)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            request.Mobile = AutoCorrectMobile(request.Mobile);
            //微信openid
            if (!string.IsNullOrWhiteSpace(request.WeChatOpenID) && request.WeChatOpenID.ToLower() == "null")
            {
                request.WeChatOpenID = "";
            }
            // 微信OpenId存在，则校验OpenId是否有效
            if (!string.IsNullOrWhiteSpace(request.WeChatOpenID))
            {
                var isValidOpenId = await IsValidOpenIdAsync(request.WeChatOpenID, request.MallID);
                if (!isValidOpenId)
                {
                    result.Code = CodeEnum.ParamsError.GetValue();
                    result.Message = CodeEnum.ParamsError.GetDesc();
                    return result;
                }
            }
            //小程序openid
            if (!string.IsNullOrWhiteSpace(request.WeChatMiniProgramOpenID) && request.WeChatMiniProgramOpenID.ToLower() == "null")
            {
                request.WeChatMiniProgramOpenID = "";
            }
            //微信openid必填
            if (string.IsNullOrWhiteSpace(request.WeChatOpenID))
            {
                result.Code = CodeEnum.UserIsNullForLogin.GetValue();
                result.Message = CodeEnum.UserIsNullForLogin.GetDesc();
                return result;
            }

            //当有手机号时，必须验证短信验证码
            if (!string.IsNullOrWhiteSpace(request.Mobile) && string.IsNullOrWhiteSpace(request.VCode) && string.IsNullOrWhiteSpace(request.EncryptedData))
            {
                result.Code = CodeEnum.UserCodeIsNull.GetValue();
                result.Message = CodeEnum.UserCodeIsNull.GetDesc();
                return result;
            }
            // 判断商场ID是否是严格限制旧版微信登录接口使用
            if (_apolloConfigForPassportService.IsStrictMall(request.MallID))
            {
                result.Code = CodeEnum.Error.GetValue();
                result.Message = $"Strict: {CodeEnum.Error.GetDesc()}";
                return result;
            }
            // 判断商场ID是否是仅限制旧版微信登录接口部分不安全参数请求使用
            if (_apolloConfigForPassportService.IsWeakLimitMall(request.MallID))
            {
                // 请求方式1：明文手机号+验证码
                var isValidMethodOne = !string.IsNullOrWhiteSpace(request.Mobile) && !string.IsNullOrWhiteSpace(request.VCode);
                // 请求方式2：加密手机号+Code，即是微信自动获取手机号
                var isValidMethodTwo = IsFromWechatMobile(request); // 是否是微信自动获取手机号
                if (!isValidMethodOne && !isValidMethodTwo)
                {
                    result.Code = CodeEnum.Error.GetValue();
                    result.Message = $"Weak: {CodeEnum.Error.GetDesc()}";
                    return result;
                }
            }

            var isFromWechatMobile = IsFromWechatMobile(request); // 是否是微信自动获取手机号
            var mobileWithoutCountryCode = request.Mobile; // 不带国际区号的手机号
            if (isFromWechatMobile)
            {
                #region 获取手机号

                var response = await GetMobileFromEncryptedDataAsync(request);
                if (response.Code != Mc.OPService.Code.CodeEnum.Success || response.Data == null)
                {
                    result.Code = -1;
                    result.Message = response.Message;
                    return result;
                }
                mobileWithoutCountryCode = response.Data.PurePhoneNumber;
                request.InternationalMobileCode = response.Data.CountryCode;
                request.Mobile = response.Data.PurePhoneNumber;
                if (IsNeedAddCountryCode(request))
                {
                    request.Mobile = CombineCountryCode(response.Data.CountryCode, response.Data.PurePhoneNumber); // 返回带国际区号的手机号
                }
                #region 用户拦截-变更参数
                interceptRequest.mobile = request.Mobile;
                interceptRequest.useComponent = true;
                #endregion
                #endregion
            }
            else
            {
                #region 国际手机号区号 (非微信自动获取手机号的需要判断商场的国际区号配置)

                //国际手机号区号
                GetMallConfigRequest reqMallConfig = new GetMallConfigRequest()
                {
                    MallID = request.MallID
                };
                var resMallConfig = Mc.Mall.Client.APIClient.GetInstance.GetMallConfig(reqMallConfig);
                bool isInternationalMobileCode = false;
                List<long> internationalMobileCodeIDList = new List<long>();
                if (resMallConfig.Code == CodeEnum.Success.GetValue())
                {
                    isInternationalMobileCode = resMallConfig.Data.IsInternationalMobileNumber;
                    internationalMobileCodeIDList = resMallConfig.Data.InternationalMobileIDList;
                }

                //如果支持国际手机号区号，则根据IDlist获取国际手机号区号List
                //从微信授权登录处如果拿出手机号对应区号如果不在接口获取的该商场支持地区范围内时，提示提示：暂不支持该地区手机号登录/注册
                if (isInternationalMobileCode && !string.IsNullOrWhiteSpace(request.InternationalMobileCode))
                {
                    GetInterMobileCodeRequest reqIMC = new GetInterMobileCodeRequest()
                    {
                        IDList = internationalMobileCodeIDList
                    };
                    var resIMC = Mc.Mall.Client.APIClient.GetInstance.GetInterMobileCodeSynchronize(reqIMC);
                    if (resIMC.Code == 1 && resIMC.Data != null)
                    {
                        List<InternationalMobileCodeModel> imcList = resIMC.Data;
                        List<InternationalMobileCodeModel> imcModelList = imcList.Where(t => t.Code == request.InternationalMobileCode).ToList();
                        if (imcModelList == null || imcModelList.Count <= 0)
                        {
                            result.Code = CodeEnum.DataIsNull.GetValue();
                            result.Message = CodeEnum.DataIsNull.GetDesc();
                            return result;
                        }

                        if (!string.IsNullOrWhiteSpace(request.AppID) && !string.IsNullOrWhiteSpace(request.Code) && !string.IsNullOrWhiteSpace(request.Mobile) && request.Mobile.IndexOf("-") < 0 && request.InternationalMobileCode != "86")
                        {
                            request.Mobile = request.InternationalMobileCode + "-" + request.Mobile;
                        }
                    }
                }

                #endregion
            }

            #region 是否需要图形验证码
            //if (!string.IsNullOrWhiteSpace(request.Keyword) && !string.IsNullOrWhiteSpace(request.GraphicVCode))
            //{
            //    //是否需要图形验证码
            //    var resVC = await CheckService(request.MallID, request.Keyword, request.Scene, request.GraphicType, request.GraphicVCode);
            //    if (resVC.Code != CodeEnum.Success.GetValue())
            //    {
            //        result.Code = resVC.Code;
            //        result.Message = resVC.Message;
            //        return result;
            //    }
            //}
            #endregion

            #region 验证短信验证码
            //验证短信验证码
            if (!string.IsNullOrWhiteSpace(request.VCode))
            {
                VerSMSCodeRequest reqSMSCode = new VerSMSCodeRequest()
                {
                    MallID = request.MallID,
                    Mobile = request.Mobile,
                    SMSType = request.SMSType,
                    VCode = request.VCode
                };
                var resCC = await _CheckCode(reqSMSCode);
                if (resCC.Code != CodeEnum.Success.GetValue())
                {
                    result.Code = resCC.Code;
                    result.Message = resCC.Message;
                    return result;
                }
            }
            #endregion

            #region 是否是有mobile的user
            var reqLoginWXMini = new LoginWxMiniRequest()
            {
                MallID = request.MallID,
                MiniOpenID = request.WeChatMiniProgramOpenID,
                UnionID = request.WeChatMiniProgramUnionID,
                Mobile = request.Mobile,
                OpenID = request.WeChatOpenID,
                SMSType = request.SMSType,
                VCode = request.VCode,
                LightUID = request.LightUID,
                MiniAppID = GetMiniAppID(request.AppID)
            };
            var resLogin = await _loginWXMini(reqLoginWXMini);

            const int userNotFoundCode = 328; // 用户不存在的Code（登录接口返回的Code）

            #region { 微信手机号，带国际区号的登录失败，则使用不带区号的手机号再次尝试登录 }
            if (isFromWechatMobile && resLogin?.Code == userNotFoundCode && request.Mobile != mobileWithoutCountryCode)
            {
                reqLoginWXMini.Mobile = mobileWithoutCountryCode;
                resLogin = await _loginWXMini(reqLoginWXMini);
                // 若不带国际区号的手机号登录成功，则纠正用户手机号为带国际区号的手机号
                await FixWechatMobileCountryCodeAsync(request, resLogin);
            }
            #endregion

            if (resLogin != null && (resLogin.Code != userNotFoundCode))
            {
                result = resLogin;
                //进行确认用户最新的用户协议的逻辑
                try
                {
                    if (result.Code == CodeEnum.Success.GetValue() && result.Data != null)
                    {
                        await Mc.ClientUser.Service.Client.APIClient.GetInstance.UserAgreementConfirmAsync(new UserAgreementConfirmRequest()
                        {
                            MallID = request.MallID,
                            UserID = result.Data.UID
                        });
                    }
                }
                catch (Exception) { }
                if (request.Mobile.Equals(result.Data?.Mobile??"") || mobileWithoutCountryCode.Equals(result.Data?.Mobile??""))
                {
                    #region 用户拦截-认证登录
                    interceptRequest.mobile = result.Data.Mobile;
                    interceptRequest.interceptPoint = 2;
                    UserRiskControlClient.UserRiskControl(interceptRequest);
                    #endregion
                }
                return result;

            }

            // 检测手机号是否存在，无手机号不创建用户
            if (string.IsNullOrWhiteSpace(request.Mobile))
            {
                result.Code = CodeEnum.UserIsNullForLogin.GetValue();
                result.Message = CodeEnum.UserIsNullForLogin.GetDesc();
                return result;
            }

            UserPostRequestV2 reqPost = new UserPostRequestV2()
            {
                UserPostCModel = new UserPostCModel()
                {
                    MallID = request.MallID,
                    Mobile = request.Mobile,
                    ID = request.UserID,
                    DataSource = DataSource.MiniWeixin,
                    BusinessSourceID = request.BusinessSourceID,
                    BusinessSourceData = request.BusinessSourceData,
                }
            };
            #region 用户拦截-认证注册
            interceptRequest.mobile = request.Mobile;
            interceptRequest.interceptPoint = 1;
            UserRiskControlClient.UserRiskControl(interceptRequest);
            #endregion
            var resPost = Mc.ClientUser.Service.Client.APIClient.GetInstance.PostUser(reqPost);
            var resLogin2 = await _loginWXMini(reqLoginWXMini);
            if (resLogin2 != null && (resLogin2.Code != userNotFoundCode))
            {
                result = resLogin2;
                if (result.Data != null)
                {
                    result.Data.IsRegister = true;
                }
                #region 用户拦截-认证登录
                interceptRequest.interceptPoint = 2;
                UserRiskControlClient.UserRiskControl(interceptRequest);
                #endregion
                return result;
            }

            #endregion
            return result;
        }


        /// <summary>
        /// LoginV3的加密接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("LoginV3_Encrypt")]
        [CheckUserToken(IsThrowException = false)]
        public async Task<UserRegisterAndLoginResponse> LoginV3_Encrypt(UserRegisterAndLoginRequest request)
        {
            if (!string.IsNullOrEmpty(request.Mobile))
            {
                request.Mobile = request.Mobile.Decrypt();
            }
            var result = await LoginV3(request);
            if (result.Data != null && !string.IsNullOrEmpty(result.Data.Mobile))
            {
                result.Data.Mobile = result.Data.Mobile.Encrypt();
            }
            return result;

        }

        /// <summary>
        /// 修复用户国际手机号问题（将用户无国际区号的手机号更新为带国际区号的手机号）
        /// </summary>
        /// <param name="request"></param>
        /// <param name="resLogin"></param>
        private static async Task FixWechatMobileCountryCodeAsync(UserRegisterAndLoginRequest request, UserRegisterAndLoginResponse resLogin)
        {
            if (resLogin?.Code == CodeEnum.Success.GetValue() && resLogin.Data?.UID > 0)
            {
                var spec = new ChangeMobileWithoutNotificationRequest()
                {
                    MallID = request.MallID,
                    Mobile = request.Mobile,
                    UID = resLogin.Data.UID,
                    Remark = "微信登录检测手机号需要更新为带国际区号手机号"
                };
                await Mc.ClientUser.Service.Client.APIClient.GetInstance.ChangeMobileWithCountryCodeAsync(spec);
            }
        }

        /// <summary>
        /// 组合国际区号和手机号
        /// </summary>
        /// <param name="countryCode">国际区号</param>
        /// <param name="mobile">不带国际区号的手机号</param>
        /// <returns></returns>
        private static string CombineCountryCode(string countryCode, string mobile) => $"{countryCode}-{mobile}";

        /// <summary>
        /// 手机号中是否需要带上国际区号前缀
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private static bool IsNeedAddCountryCode(UserRegisterAndLoginRequest request)
        {
            return !string.IsNullOrWhiteSpace(request.AppID)
                   && !string.IsNullOrWhiteSpace(request.Code)
                   && !string.IsNullOrWhiteSpace(request.Mobile)
                   && request.Mobile?.IndexOf("-") < 0
                   && request.InternationalMobileCode != "86";
        }

        /// <summary>
        /// 是否来源于微信手机号
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private static bool IsFromWechatMobile(UserRegisterAndLoginRequest request)
        {
            return !string.IsNullOrWhiteSpace(request.EncryptedData) && !string.IsNullOrWhiteSpace(request.Iv);
        }

        private static async Task<Mc.OPService.ContractModel.ResponseModel<MiniPhoneNumberModel>> GetMobileFromEncryptedDataAsync(UserRegisterAndLoginRequest request)
        {
            var criteria = new Mc.OPService.ContractModel.WxMini.PhoneNunberAuthorRequest()
            {
                MallID = request.MallID,
                AppID = request.AppID,
                Code = request.Code,
                EncryptedData = request.EncryptedData,
                Iv = request.Iv
            };
            return await Mc.OPService.Client.APIClient.GetInstance.GetPhoneNumberExtAsync(criteria);
        }

        public async Task<UserRegisterAndLoginResponse> LoginV3ForChangeAccount(UserRegisterAndLoginRequest request)
        {
            UserRegisterAndLoginResponse result = new UserRegisterAndLoginResponse();
            result.Code = -1;
            if (request.MallID <= 0)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            //微信openid
            if (!string.IsNullOrWhiteSpace(request.WeChatOpenID) && request.WeChatOpenID.ToLower() == "null")
            {
                request.WeChatOpenID = "";
            }
            //小程序openid
            if (!string.IsNullOrWhiteSpace(request.WeChatMiniProgramOpenID) && request.WeChatMiniProgramOpenID.ToLower() == "null")
            {
                request.WeChatMiniProgramOpenID = "";
            }
            //微信openid必填
            if (string.IsNullOrWhiteSpace(request.WeChatOpenID))
            {
                result.Code = CodeEnum.UserIsNullForLogin.GetValue();
                result.Message = CodeEnum.UserIsNullForLogin.GetDesc();
                return result;
            }
            //当有手机号时，必须验证短信验证码
            if (!string.IsNullOrWhiteSpace(request.Mobile) && string.IsNullOrWhiteSpace(request.VCode) && string.IsNullOrWhiteSpace(request.EncryptedData))
            {
                result.Code = CodeEnum.UserCodeIsNull.GetValue();
                result.Message = CodeEnum.UserCodeIsNull.GetDesc();
                return result;
            }

            var isFromWechatMobile = string.IsNullOrWhiteSpace(request.Mobile) && IsFromWechatMobile(request); // 是否是微信自动获取手机号
            var mobileWithoutCountryCode = request.Mobile; // 不带国际区号的手机号
            if (isFromWechatMobile)
            {
                #region 获取手机号

                var response = await GetMobileFromEncryptedDataAsync(request);
                if (response.Code != Mc.OPService.Code.CodeEnum.Success || response.Data == null)
                {
                    result.Code = -1;
                    result.Message = response.Message;
                    return result;
                }
                mobileWithoutCountryCode = response.Data.PurePhoneNumber;
                request.InternationalMobileCode = response.Data.CountryCode;
                request.Mobile = response.Data.PurePhoneNumber;
                if (IsNeedAddCountryCode(request))
                {
                    request.Mobile = CombineCountryCode(response.Data.CountryCode, response.Data.PurePhoneNumber); // 返回带国际区号的手机号
                }
                #endregion
            }
            else
            {
                #region 国际手机号区号

                //国际手机号区号
                GetMallConfigRequest reqMallConfig = new GetMallConfigRequest()
                {
                    MallID = request.MallID
                };
                var resMallConfig = Mc.Mall.Client.APIClient.GetInstance.GetMallConfig(reqMallConfig);
                bool isInternationalMobileCode = false;
                List<long> internationalMobileCodeIDList = new List<long>();
                if (resMallConfig.Code == CodeEnum.Success.GetValue())
                {
                    isInternationalMobileCode = resMallConfig.Data.IsInternationalMobileNumber;
                    internationalMobileCodeIDList = resMallConfig.Data.InternationalMobileIDList;
                }

                //如果支持国际手机号区号，则根据IDlist获取国际手机号区号List
                //从微信授权登录处如果拿出手机号对应区号如果不在接口获取的该商场支持地区范围内时，提示提示：暂不支持该地区手机号登录/注册
                if (isInternationalMobileCode && !string.IsNullOrWhiteSpace(request.InternationalMobileCode))
                {
                    GetInterMobileCodeRequest reqIMC = new GetInterMobileCodeRequest()
                    {
                        IDList = internationalMobileCodeIDList
                    };
                    var resIMC = Mc.Mall.Client.APIClient.GetInstance.GetInterMobileCodeSynchronize(reqIMC);
                    if (resIMC.Code == 1 && resIMC.Data != null)
                    {
                        List<InternationalMobileCodeModel> imcList = resIMC.Data;
                        List<InternationalMobileCodeModel> imcModelList = imcList.Where(t => t.Code == request.InternationalMobileCode).ToList();
                        if (imcModelList == null || imcModelList.Count <= 0)
                        {
                            result.Code = CodeEnum.DataIsNull.GetValue();
                            result.Message = CodeEnum.DataIsNull.GetDesc();
                            return result;
                        }

                        if (!string.IsNullOrWhiteSpace(request.AppID) && !string.IsNullOrWhiteSpace(request.Code) && !string.IsNullOrWhiteSpace(request.Mobile) && request.Mobile.IndexOf("-") < 0 && request.InternationalMobileCode != "86")
                        {
                            request.Mobile = request.InternationalMobileCode + "-" + request.Mobile;
                        }
                    }
                }

                #endregion
            }

            #region 是否需要图形验证码
            //if (!string.IsNullOrWhiteSpace(request.Keyword) && !string.IsNullOrWhiteSpace(request.GraphicVCode))
            //{
            //    //是否需要图形验证码
            //    var resVC = await CheckService(request.MallID, request.Keyword, request.Scene, request.GraphicType, request.GraphicVCode);
            //    if (resVC.Code != CodeEnum.Success.GetValue())
            //    {
            //        result.Code = resVC.Code;
            //        result.Message = resVC.Message;
            //        return result;
            //    }
            //}
            #endregion

            #region 验证短信验证码
            //验证短信验证码
            if (!string.IsNullOrWhiteSpace(request.VCode))
            {
                VerSMSCodeRequest reqSMSCode = new VerSMSCodeRequest()
                {
                    MallID = request.MallID,
                    Mobile = request.Mobile,
                    SMSType = request.SMSType,
                    VCode = request.VCode
                };
                var resCC = await _CheckCode(reqSMSCode);
                if (resCC.Code != CodeEnum.Success.GetValue())
                {
                    result.Code = resCC.Code;
                    result.Message = resCC.Message;
                    return result;
                }
            }
            #endregion

            #region 是否是有mobile的user

            var reqLoginWXMini = new LoginWxMiniRequest()
            {
                MallID = request.MallID,
                MiniOpenID = request.WeChatMiniProgramOpenID,
                UnionID = request.WeChatMiniProgramUnionID,
                Mobile = request.Mobile,
                OpenID = request.WeChatOpenID,
                SMSType = request.SMSType,
                VCode = request.VCode,
                LightUID = request.LightUID,
                MiniAppID = GetMiniAppID(request.AppID)
            };
            var resLogin = await _loginWXMini(reqLoginWXMini);

            const int userNotFoundCode = 328; // 用户不存在的Code（登录接口返回的Code）

            #region { 微信手机号，带国际区号的登录失败，则使用不带区号的手机号再次尝试登录 }
            if (isFromWechatMobile && resLogin?.Code == userNotFoundCode && request.Mobile != mobileWithoutCountryCode)
            {
                reqLoginWXMini.Mobile = mobileWithoutCountryCode;
                resLogin = await _loginWXMini(reqLoginWXMini);
                // 若不带国际区号的手机号登录成功，则纠正用户手机号为带国际区号的手机号
                await FixWechatMobileCountryCodeAsync(request, resLogin);
            }
            #endregion

            if (resLogin != null && (resLogin.Code != userNotFoundCode))
            {
                result = resLogin;
                //进行确认用户最新的用户协议的逻辑
                try
                {
                    if (result.Code == CodeEnum.Success.GetValue() && result.Data != null)
                    {
                        await Mc.ClientUser.Service.Client.APIClient.GetInstance.UserAgreementConfirmAsync(new UserAgreementConfirmRequest()
                        {
                            MallID = request.MallID,
                            UserID = result.Data.UID
                        });
                    }
                }
                catch (Exception) { }
                return result;

            }
            var reqPost = new UserPostRequestV2()
            {
                UserPostCModel = new UserPostCModel()
                {
                    MallID = request.MallID,
                    Mobile = request.Mobile,
                    ID = request.UserID,
                    DataSource = DataSource.MiniWeixin,
                    BusinessSourceID = request.BusinessSourceID,
                    BusinessSourceData = request.BusinessSourceData
                }
            };
            var resPost = Mc.ClientUser.Service.Client.APIClient.GetInstance.PostUser(reqPost);
            var resLogin2 = await _loginWXMini(reqLoginWXMini);
            if (resLogin2 != null && (resLogin2.Code != userNotFoundCode))
            {
                result = resLogin2;
                if (result.Data != null)
                {
                    result.Data.IsRegister = true;
                }
                return result;
            }
            #endregion
            return result;
        }

        /// <summary>
        /// 小程序登录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private async Task<UserRegisterAndLoginResponse> _loginWXMini(LoginWxMiniRequest request)
        {
            UserRegisterAndLoginResponse result = new UserRegisterAndLoginResponse();
            result.Data = new UserRegisterAndLoginCModel();
            UserLoginCModelResponse resLogin = await Mc.ClientUser.Service.Client.APIClient.GetInstance.LoginWxMiniAsync(request);
            if (resLogin.Code != CodeEnum.Success.GetValue())
            {
                result.Code = resLogin.Code;
                result.Message = resLogin.Message;
                return result;
            }
            result.Data = ModelConverter.ConvertObject<UserLoginCModel, UserRegisterAndLoginCModel>(resLogin.Data);

            #region GetUser
            var userID = resLogin.Data.UID;
            UserGetRequest reqUserLogin = new UserGetRequest()
            {
                MallID = request.MallID,
                UID = userID
            };
            var resUserLogin = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(reqUserLogin);
            if (resUserLogin.Code == CodeEnum.Success.GetValue() && resUserLogin.Data != null)
            {
                result.Data.NickName = resUserLogin.Data.NickName;
                result.Data.Avatar = resUserLogin.Data.Avatar;
                result.Data.Mobile = resUserLogin.Data.Mobile;
            }
            #endregion

            return result;
        }


        #region 验证图形验证码
        /// <summary>
        /// 内部接口 Service端 验证图形验证码
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="keyword"></param>
        /// <param name="scene"></param>
        /// <param name="type"></param>
        /// <param name="vcode"></param>
        /// <returns></returns>
        private async Task<Mc.Common.Service.ContractModel.ResponseModel> CheckService(long mallID, string keyword, MobileType scene, int type, string vcode)
        {
            Mc.Common.Service.ContractModel.ResponseModel result = new Mc.Common.Service.ContractModel.ResponseModel();
            if (string.IsNullOrWhiteSpace(vcode))
            {
                return result;
            }
            //是否需要图形验证码
            Mc.Mall.Service.ContractModel.GetMallConfigRequest reqMallConfig = new Mc.Mall.Service.ContractModel.GetMallConfigRequest()
            {
                MallID = mallID
            };
            var resMallConfig = Mc.Mall.Client.APIClient.GetInstance.GetMallConfig(reqMallConfig);
            if (resMallConfig.Code == CodeEnum.Success.GetValue())
            {
                if (resMallConfig.Data.IsRegVerifiCode)
                {
                    //验证图形验证码
                    Mc.Common.Service.ContractModel.CheckVCodeRequest reqSVCode = new Mc.Common.Service.ContractModel.CheckVCodeRequest()
                    {
                        MallID = mallID,
                        Keyword = keyword,
                        Scene = scene,
                        Type = type,
                        VCode = vcode
                    };
                    var resVC = await Mc.Common.Service.Client.CommonServiceClient.GetInstance.CheckVCodeSSAsync(reqSVCode);
                    if (resVC.Code != CodeEnum.Success.GetValue())
                    {
                        result.Code = CodeEnum.GraphicVcodeIsError.GetValue();
                        result.Message = CodeEnum.GraphicVcodeIsError.GetDesc();
                        return result;
                    }
                }
            }
            return result;
        }
        #endregion

        #region 验证短信验证码
        /// <summary>
        /// 验证短信验证码
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private async Task<VerSMSCodeResponse> _CheckCode(VerSMSCodeRequest request)
        {
            VerSMSCodeResponse result = new VerSMSCodeResponse();
            if (string.IsNullOrWhiteSpace(request.VCode))
            {
                return result;
            }

            //验证参数|| string.IsNullOrWhiteSpace(request.Mobile) || string.IsNullOrWhiteSpace(request.VCode)
            if (request.MallID <= 0 || request.SMSType <= 0)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            //if (!string.IsNullOrWhiteSpace(request.Mobile) && request.Mobile.Length != 11)
            //{
            //    result.Code = CodeEnum.UserPhoneIsError.GetValue();
            //    result.Message = CodeEnum.UserPhoneIsError.GetDesc();
            //    return result;
            //}

            //验证短信验证码
            var resCode = await Mc.ClientUser.Service.Client.APIClient.GetInstance.VerSMSCodeAsync(request);
            if (resCode.Code != CodeEnum.Success.GetValue())
            {
                result.Code = resCode.Code;
                result.Message = resCode.Message;
                return result;
            }

            return result;
        }
        #endregion


        /// <summary>
        /// 根据code获取小程序openid
        /// 目前不知道这个方法有没有实际的调用，暂时保留这个方法
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("GetWeChatMiniProgramOpenID")]
        public string GetWeChatMiniProgramOpenID(Service.ContractModel.DTO.WxMiniIdentityRequest request)
        {
            var result = LiteApp.API.Client.LiteAppServiceClient.GetInstance.GetWxMiniIdentity(request);
            if (result.Code == Code.ApiReponseCode.Success)
            {
                return result.Data.OpenId;
            }
            return null;
        }

        /// <summary>
        /// 根据code获取小程序openid
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("GetWxMiniOpenID")]
        public async Task<Models.ResponseModel<GetWxMiniOpenIdModel>> GetWxMiniOpenID(Service.ContractModel.DTO.WxMiniIdentityRequest request)
        {
            Models.ResponseModel<GetWxMiniOpenIdModel> result = new Models.ResponseModel<GetWxMiniOpenIdModel>()
            {
                Code = 1,
                Data = new GetWxMiniOpenIdModel()
            };
            var response = await LiteApp.API.Client.LiteAppServiceClient.GetInstance.GetWxMiniIdentityAsync(request);
            if (response.Code == Code.ApiReponseCode.Success)
            {
                result.Data.WxMiniOpenId = response.Data.OpenId;
                result.Data.WxMiniUnionId = response.Data.UnionId;
            }
            return result;
        }

        #region 第三方登录
        /// <summary>
        /// 通过手机号或者UserID获取User
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("LoginForThird")]
        public async Task<LoginForThirdCModelResponse> LoginForThird(Models.LoginForThirdRequest request)
        {
            #region 用户拦截-初始化参数
            InterceptRequest interceptRequest = new InterceptRequest()
            {
                mallId = request.MallID,
                snsType = request.SNSType.GetValue(),
                mobile = request.Mobile,
            };
            #endregion
            LoginForThirdCModelResponse result = new LoginForThirdCModelResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            //验证参数  || string.IsNullOrWhiteSpace(request.Mobile) || string.IsNullOrWhiteSpace(request.VCode) || request.SMSType <= 0
            if (request.MallID <= 0)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            request.Mobile = AutoCorrectMobile(request.Mobile);

            //是否不验证 短信验证码 和 图形验证码
            if (!request.NotVCodeAndGraphicVCode)
            {
                //是否需要图形验证码
                //var resVC = await CheckClient(request.MallID, request.Keyword, request.Scene, request.GraphicVCode, request.GraphicType);
                //if (resVC.Code != CodeEnum.Success.GetValue())
                //{
                //    result.Code = resVC.Code;
                //    result.Message = resVC.Message;
                //    return result;
                //}

                //验证短信验证码
                VerSMSCodeRequest reqSMS = new VerSMSCodeRequest()
                {
                    MallID = request.MallID,
                    SNSType = request.SNSType,
                    Mobile = request.Mobile,
                    SMSType = request.SMSType,
                    VCode = request.VCode,
                };
                var resCode = await Mc.ClientUser.Service.Client.APIClient.GetInstance.VerSMSCodeAsync(reqSMS);
                if (resCode.Code != CodeEnum.Success.GetValue())
                {
                    result.Code = resCode.Code;
                    result.Message = resCode.Message;
                    return result;
                }
            }

            var mnpOpenid = request.OpenID;
            var mnpUnionID = "";
            //根据code获取openid
            if (!string.IsNullOrWhiteSpace(request.Code))
            {
                LiteApp.Service.ContractModel.DTO.WxMiniIdentityRequest reqWXMini = new Service.ContractModel.DTO.WxMiniIdentityRequest()
                {
                    MallId = request.MallID,
                    AuthCode = request.Code,
                    AppId = request.AppID
                };
                var resWXMini = await Mallcoo.LiteApp.API.Client.LiteAppServiceClient.GetInstance.GetWxMiniIdentityAsync(reqWXMini);
                if (resWXMini.Code != Code.ApiReponseCode.Success)
                {
                    result.Code = resWXMini.Code.GetValue();
                    result.Message = resWXMini.Message;
                    return result;
                }
                mnpOpenid = resWXMini.Data.OpenId;
                mnpUnionID = resWXMini.Data.UnionId;
            }

            Mc.ClientUser.Service.ContractModel.LoginForThirdRequest reqThird = new Mc.ClientUser.Service.ContractModel.LoginForThirdRequest()
            {
                MallID = request.MallID,
                Mobile = request.Mobile,
                OpenID = mnpOpenid,
                SNSType = request.SNSType,
                UserID = request.UserID
            };
            var resThird = await Mc.ClientUser.Service.Client.APIClient.GetInstance.LoginForThirdAsync(reqThird);
            if (resThird.Code != CodeEnum.Success.GetValue())
            {
                result.Code = resThird.Code;
                result.Message = resThird.Message;
                result.Data = new LoginForThirdCModel();
                result.Data.WeChatMiniProgramOpenID = mnpOpenid;
                result.Data.WeChatMiniProgramUnionID = mnpUnionID;
                return result;
            }

            result.Data = ModelConverter.ConvertObject<UserLoginCModel, Models.LoginForThirdCModel>(resThird.Data);
            result.Data.WeChatMiniProgramOpenID = mnpOpenid;
            result.Data.WeChatMiniProgramUnionID = mnpUnionID;

            #region GetUser
            UserGetRequest reqUserLogin = new UserGetRequest()
            {
                MallID = request.MallID,
                UID = resThird.Data.UID
            };
            var resUserLogin = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(reqUserLogin);
            if (resUserLogin.Code == CodeEnum.Success.GetValue() && resUserLogin.Data != null)
            {
                result.Data.NickName = resUserLogin.Data.NickName;
                result.Data.Avatar = resUserLogin.Data.Avatar;
            }
            #endregion
            #region 用户拦截-认证登录
            if (request.Mobile.Equals(result.Data.Mobile)) {
                interceptRequest.interceptPoint = 2;
                UserRiskControlClient.UserRiskControl(interceptRequest);
            }
            #endregion
            return result;
        }


        /// <summary>
        /// 通过手机号或者UserID获取User
        /// 2023-10-10 限制登录场景（小程序OpenId+公众号OpenId有效性校验）：1-小程序OpenId登录 ｜ 2-已登录用户+公众号OpenId的方式登录 ｜ 3-明文手机号+验证码登录 ｜ 4-小程序AuthCode方式登录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("LoginForThirdV2")]
        //[Intercept]
        [CheckUserToken(IsThrowException = false)]
        public async Task<LoginForThirdCModelResponse> LoginForThirdV2(Models.LoginForThirdRequest request)
        {
            if (!await InterceptUtil.Check(Request, request.MallID))
            {
                return new LoginForThirdCModelResponse { Code = -1, Message = "接口已下线" };
            }
            #region 用户拦截-初始化参数
            InterceptRequest interceptRequest = new InterceptRequest()
            {
                mallId = request.MallID,
                snsType = request.SNSType.GetValue(),
                mobile = request.Mobile,
            };
            #endregion
            LoginForThirdCModelResponse result = new LoginForThirdCModelResponse();
            result.Data = new LoginForThirdCModel();

            #region { 参数校验和纠正 }

            if (request == null)
            {
                result.Code = (int)LiteAppApiCode.ParamError;
                result.Message = LiteAppApiCode.ParamError.GetDesc();
                return result;
            }

            //验证参数  || string.IsNullOrWhiteSpace(request.Mobile) || string.IsNullOrWhiteSpace(request.VCode) || request.SMSType <= 0
            if (request.MallID <= 0)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            // 纠正微信公众号openid 
            request.WxOpenID = AutoCorrectValue(request.WxOpenID);
            // 纠正微信小程序openid
            request.OpenID = AutoCorrectValue(request.OpenID);
            // 校验公众号OpenId
            if (!string.IsNullOrWhiteSpace(request.WxOpenID))
            {
                var isValidOpenId = await IsValidOpenIdAsync(request.WxOpenID, request.MallID);
                if (!isValidOpenId)
                {
                    result.Code = CodeEnum.ParamsError.GetValue();
                    result.Message = CodeEnum.ParamsError.GetDesc();
                    return result;
                }
            }

            // 校验小程序OpenId
            // if (!string.IsNullOrWhiteSpace(request.OpenID))
            // {
            //     var isValidOpenId = await IsValidMiniOpenIdAsync(request.OpenID, request.MallID);
            //     if (!isValidOpenId)
            //     {
            //         result.Code = CodeEnum.ParamsError.GetValue();
            //         result.Message = CodeEnum.ParamsError.GetDesc();
            //         return result;
            //     }
            // }

            // 非手机号验证码方式，则将前端手机号参数置为空；否则纠正手机号错误字符串
            if (!string.IsNullOrWhiteSpace(request.Mobile))
            {
                if (string.IsNullOrWhiteSpace(request.VCode))
                {
                    request.Mobile = string.Empty;
                }
                else
                {
                    request.Mobile = AutoCorrectMobile(request.Mobile);
                    request.NotVCodeAndGraphicVCode = false;
                }
            }

            UserCModel userInfo = null;
            // 登录状态下获取已登录用户手机号
            if (!string.IsNullOrWhiteSpace(UserToken) && UID > 0)
            {
                userInfo = await GetUserAsync(request.MallID, UID);
                if (userInfo != null)
                {
                    request.Mobile = userInfo.Mobile;
                }
            }

            #endregion

            // 判断商场ID是否是严格限制旧版微信登录接口使用
            if (_apolloConfigForPassportService.IsStrictMall(request.MallID))
            {
                result.Code = CodeEnum.Error.GetValue();
                result.Message = $"Strict: {CodeEnum.Error.GetDesc()}";
                return result;
            }
            //是否不验证 短信验证码 和 图形验证码
            if (!request.NotVCodeAndGraphicVCode)
            {
                //是否需要图形验证码
                //var resVC = await CheckClient(request.MallID, request.Keyword, request.Scene, request.GraphicVCode, request.GraphicType);
                //if (resVC.Code != CodeEnum.Success.GetValue())
                //{
                //    result.Code = resVC.Code;
                //    result.Message = resVC.Message;
                //    return result;
                //}

                //验证短信验证码
                VerSMSCodeRequest reqSMS = new VerSMSCodeRequest()
                {
                    MallID = request.MallID,
                    SNSType = request.SNSType,
                    Mobile = request.Mobile,
                    SMSType = request.SMSType,
                    VCode = request.VCode,
                };
                var resCode = await Mc.ClientUser.Service.Client.APIClient.GetInstance.VerSMSCodeAsync(reqSMS);
                if (resCode.Code != CodeEnum.Success.GetValue())
                {
                    result.Code = resCode.Code;
                    result.Message = resCode.Message;
                    return result;
                }
            }

            var mnpOpenid = request.OpenID;
            var mnpUnionID = request.MnpUnionID;
            //根据code获取openid
            if (!string.IsNullOrWhiteSpace(request.Code))
            {
                LiteApp.Service.ContractModel.DTO.WxMiniIdentityRequest reqWXMini = new Service.ContractModel.DTO.WxMiniIdentityRequest()
                {
                    MallId = request.MallID,
                    AuthCode = request.Code,
                    AppId = request.AppID
                };
                var resWXMini = await Mallcoo.LiteApp.API.Client.LiteAppServiceClient.GetInstance.GetWxMiniIdentityAsync(reqWXMini);
                if (resWXMini.Code != Code.ApiReponseCode.Success)
                {
                    result.Code = resWXMini.Code.GetValue();
                    result.Message = resWXMini.Message;
                    return result;
                }
                mnpOpenid = resWXMini.Data.OpenId;
                mnpUnionID = resWXMini.Data.UnionId;
            }

            // 登录前字段校验
            if (string.IsNullOrWhiteSpace(request.Mobile) && string.IsNullOrWhiteSpace(request.WxOpenID) && string.IsNullOrWhiteSpace(mnpOpenid))
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            var reqLoginWxMini = new LoginWxMiniRequest()
            {
                MallID = request.MallID,
                MiniOpenID = mnpOpenid,
                Mobile = request.Mobile,
                OpenID = request.WxOpenID,
                UnionID = mnpUnionID,
                LightUID = request.LightUID,
                MiniAppID = GetMiniAppID(request.AppID)
            };
            var resLoginWxMini = await _loginWXMini(reqLoginWxMini);
            if (resLoginWxMini.Code != CodeEnum.Success.GetValue())
            {
                result.Code = resLoginWxMini.Code;
                result.Message = resLoginWxMini.Message;
                result.Data.WeChatMiniProgramOpenID = mnpOpenid;
                result.Data.WeChatMiniProgramUnionID = mnpUnionID;
                return result;
            }
            result.Data = ModelConverter.ConvertObject<UserRegisterAndLoginCModel, LoginForThirdCModel>(resLoginWxMini.Data);

            result.Data.WeChatMiniProgramOpenID = mnpOpenid;
            result.Data.WeChatMiniProgramUnionID = mnpUnionID;

            #region GetUser

            if (userInfo == null)
            {
                userInfo = await GetUserAsync(request.MallID, resLoginWxMini.Data.UID);
            }

            if (userInfo != null)
            {
                result.Data.NickName = userInfo.NickName;
                result.Data.Avatar = userInfo.Avatar;
            }

            #endregion
            #region 用户拦截-认证登录
            if (string.IsNullOrEmpty(request.Mobile)||request.Mobile.Equals(result.Data.Mobile))
            {
                interceptRequest.interceptPoint = 2;
                interceptRequest.mobile = result.Data.Mobile;
                UserRiskControlClient.UserRiskControl(interceptRequest);
            }
            #endregion
            return result;
        }

        /// <summary>
        /// LoginForThirdV2的加密接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("LoginForThirdV2_Encrypt")]
        [CheckUserToken(IsThrowException = false)]
        public async Task<LoginForThirdCModelResponse> LoginForThirdV2_Encrypt(Models.LoginForThirdRequest request)
        {
            if (!string.IsNullOrEmpty(request.Mobile))
            {
                request.Mobile = request.Mobile.Decrypt();
            }
            var result = await LoginForThirdV2(request);
            if (result.Data != null && !string.IsNullOrEmpty(result.Data.Mobile))
            {
                result.Data.Mobile = result.Data.Mobile.Encrypt();
            }
            return result;
        }
        private async Task<UserCModel> GetUserAsync(long mallId, long userId)
        {
            var request = new UserGetRequest()
            {
                MallID = mallId,
                UID = userId
            };
            var response = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(request);
            if (response.Code == CodeEnum.Success.GetValue() && response.Data != null)
            {
                return response.Data;
            }

            return null;
        }

        #endregion

        #region 验证图形验证码
        /// <summary>
        /// 内部接口 Client端 验证图形验证码
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private async Task<Mc.ClientUser.Service.ContractModel.ResponseModel> CheckClient(long mallID, string keyword, MobileType scene, string vcode, int type)
        {
            Mc.ClientUser.Service.ContractModel.ResponseModel result = new Mc.ClientUser.Service.ContractModel.ResponseModel();

            //是否需要图形验证码
            GetMallConfigRequest reqMallConfig = new GetMallConfigRequest()
            {
                MallID = mallID
            };

            var isRegVerifiCode = false;
            //读取cache
            var cache = await Mc.Common.Cache.CommonCache.Instance.GetAsync(mallID, Mc.Common.Cache.CommonCache.CommonCacheEnum.IsRegVerifiCode);
            if (cache != null)
            {
                isRegVerifiCode = bool.Parse(cache);
            }
            else
            {
                var resMallConfig = Mc.Mall.Client.APIClient.GetInstance.GetMallConfig(reqMallConfig);
                if (resMallConfig.Code != CodeEnum.Success.GetValue())
                {
                    result.Code = resMallConfig.Code;
                    result.Message = resMallConfig.Message;
                    return result;
                }
                isRegVerifiCode = resMallConfig.Data.IsRegVerifiCode;
                //存入cache
                await Mc.Common.Cache.CommonCache.Instance.SetAsync(mallID, Mc.Common.Cache.CommonCache.CommonCacheEnum.IsRegVerifiCode, isRegVerifiCode.ToString());
            }

            if (isRegVerifiCode)
            {
                //判断 参数是否有值
                if (mallID <= 0 || string.IsNullOrWhiteSpace(keyword) || string.IsNullOrWhiteSpace(vcode))
                {
                    result.Code = CodeEnum.ParamsError.GetValue();
                    result.Message = CodeEnum.ParamsError.GetDesc();
                    return result;
                }

                //验证图形验证码
                CheckVCodeRequest reqCVCode = new CheckVCodeRequest()
                {
                    MallID = mallID,
                    Keyword = keyword,
                    Scene = scene,
                    Type = type,
                    VCode = vcode
                };
                Mc.Common.Service.ContractModel.ResponseModel resVC = await Mc.Common.Service.Client.CommonServiceClient.GetInstance.CheckVCodeCSAsync(reqCVCode);
                if (resVC.Code != CodeEnum.Success.GetValue())
                {
                    result.Code = CodeEnum.GraphicVcodeIsError.GetValue();
                    result.Message = CodeEnum.GraphicVcodeIsError.GetDesc();
                    return result;
                }
            }

            return result;
        }
        #endregion

        #region 合并用户
        /// <summary>
        /// 合并用户
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        [Route("MergeWX")]
        public async Task<Models.UserMergeResponse> MergeWX(Models.UserMergeRequest request)
        {
            Models.UserMergeResponse result = new Models.UserMergeResponse();
            result.Data = new UserMergeCModel();
            //验证参数
            if (request.MallID <= 0 || string.IsNullOrWhiteSpace(request.Mobile))
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            request.Mobile = AutoCorrectMobile(request.Mobile);

            //微信openid 
            if (!string.IsNullOrWhiteSpace(request.WeChatOpenID) && request.WeChatOpenID.ToLower() == "null")
            {
                request.WeChatOpenID = "";
            }
            //小程序openid
            if (!string.IsNullOrWhiteSpace(request.WeChatMiniProgramOpenID) && request.WeChatMiniProgramOpenID.ToLower() == "null")
            {
                request.WeChatMiniProgramOpenID = "";
            }
            //合并用户
            Mc.ClientUser.Service.ContractModel.UserMergeRequest reqMerge = new Mc.ClientUser.Service.ContractModel.UserMergeRequest()
            {
                MallID = request.MallID,
                Mobile = request.Mobile,
                OauthID = request.WeChatMiniProgramOpenID,
                SNSType = request.SNSType,
                MergeFromUID = UID
            };
            var resMerge = await Mc.ClientUser.Service.Client.APIClient.GetInstance.UserMergeAsync(reqMerge);
            if (resMerge.Code != CodeEnum.Success.GetValue())
            {
                result.Code = resMerge.Code;
                result.Message = resMerge.Message;
                return result;
            }
            result.Data.MergeUserHasMallCard = resMerge.Data.MergeUserHasMallCard;

            var wechatOpenID = request.WeChatOpenID;
            if (string.IsNullOrWhiteSpace(wechatOpenID))
            {
                GetUserSNSInfoRequest reqUserSNS = new GetUserSNSInfoRequest()
                {
                    MallID = request.MallID,
                    UserID = request.UserID,
                    SNSType = SNSType.WeiXin
                };
                var resUserSNS = Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserSNSInfo(reqUserSNS);
                if (resUserSNS != null && resUserSNS.Data != null)
                {
                    wechatOpenID = resUserSNS.Data.OpenID;
                }
            }

            long newUserID = 0;
            if (!string.IsNullOrWhiteSpace(request.Mobile))
            {
                UserGetRequest reqUser = new UserGetRequest()
                {
                    MallID = request.MallID,
                    Mobile = request.Mobile
                };
                var resUser = Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUser(reqUser);
                if (resUser != null && resUser.Data != null)
                {
                    newUserID = resUser.Data.ID;
                }
            }

            UserPostRequestV2 reqUserPost = new UserPostRequestV2()
            {
                UserPostCModel = new UserPostCModel()
                {
                    MallID = request.MallID,
                    ID = newUserID,
                    OpenID = wechatOpenID,
                    SNSType = SNSType.WeiXin,
                    DataSource = DataSource.MiniWeixin
                }
            };
            var resUserPost = Mc.ClientUser.Service.Client.APIClient.GetInstance.PostUser(reqUserPost);
            if (resUserPost.Code != CodeEnum.Success.GetValue())
            {
                result.Code = resUserPost.Code;
                result.Message = resUserPost.Message;
                return result;
            }

            ////token设置过期
            //var token = request.Header.Token;
            //if (!string.IsNullOrWhiteSpace(token))
            //{
            //    Mc.ClientUser.Service.ContractModel.RequestModel reqLogOut = new Mc.ClientUser.Service.ContractModel.RequestModel()
            //    {
            //        Header = new Raven.Rpc.IContractModel.Header()
            //        {
            //            Token = token.Split(',')[0]
            //        }
            //    };
            //    var resLogOut = Mc.ClientUser.Service.Client.APIClient.GetInstance.LoginOut(reqLogOut);
            //}

            //获取用户token
            LoginWxMiniRequest reqLoginWXMini = new LoginWxMiniRequest()
            {
                MallID = request.MallID,
                MiniOpenID = request.WeChatMiniProgramOpenID,
                OpenID = request.WeChatOpenID,
                Mobile = request.Mobile,
                MiniAppID = GetMiniAppID(string.Empty)
            };
            var resLogin = Mc.ClientUser.Service.Client.APIClient.GetInstance.LoginWxMini(reqLoginWXMini);
            if (resLogin.Code != CodeEnum.Success.GetValue())
            {
                result.Code = resLogin.Code;
                result.Message = resLogin.Message;
                return result;
            }
            result.Data.UID = resLogin.Data.UID;
            result.Data.Token = resLogin.Data.Token;
            result.Data.ProjectType = resLogin.Data.ProjectType;
            result.Data.Mobile = !string.IsNullOrWhiteSpace(resLogin.Data.Mobile) ? resLogin.Data.Mobile : request.Mobile;

            return result;
        }

        /// <summary>
        ///MergeWX的加密接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("MergeWX_Encrypt")]
        [CheckUserToken(IsThrowException = false)]
        public async Task<Models.UserMergeResponse> MergeWX_Encrypt(Models.UserMergeRequest request)
        {
            if (!string.IsNullOrEmpty(request.Mobile))
            {
                request.Mobile = request.Mobile.Decrypt();
            }
            var result = await MergeWX(request);
            if (result.Data != null && !string.IsNullOrEmpty(result.Data.Mobile))
            {
                result.Data.Mobile = result.Data.Mobile.Encrypt();
            }
            return result;
        }

        #endregion

        #region 判断token是否正确，并且登录
        [HttpPost]
        [Route("CheckTokenAndLogin")]
        [CheckUserToken]
        public UserRegisterAndLoginResponse CheckTokenAndLogin(CheckTokenAndLoginRequest request)
        {
            UserRegisterAndLoginResponse result = new UserRegisterAndLoginResponse();
            var uid = UID;
            //根据UID获取用户信息
            UserGetRequest reqUser = new UserGetRequest()
            {
                MallID = request.MallID,
                UID = UID
            };
            Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUser(reqUser);
            //绑定MNPopenid跟user的关联关系（TODO）


            return result;
        }
        #endregion

        /// <summary>
        /// 根据手机号该用户是否存在
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private async Task<CheckUserByMobileCModelResponse> _CheckUserByMobile(CheckUserByMobileCModelRequest request)
        {
            CheckUserByMobileCModelResponse result = new CheckUserByMobileCModelResponse();
            if (string.IsNullOrWhiteSpace(request.Mobile))
            {
                return result;
            }
            //验证参数 || 
            if (request.MallID <= 0)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            result = await Mc.ClientUser.Service.Client.APIClient.GetInstance.CheckUserByMobileForRegisterAsync(request);
            if (result.Code == CodeEnum.UserIsNull.GetValue())
            {
                result.Code = 1;
            }
            return result;
        }

        #region 绑定手机号
        /// <summary>
        /// 绑定手机号
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        [Route("CheckAndBindMobile")]
        public async Task<BindMobileResponse> CheckAndBindMobile(BindMobileRequest request)
        {
            #region XSS处理
            request.OauthID = Mc.Web.Util.XSSHelper.XSSFilter(request.OauthID);
            #endregion

            BindMobileResponse result = new BindMobileResponse();
            result.Data = new BindMobileCModel();
            //验证参数
            if (request.MallID <= 0 || string.IsNullOrWhiteSpace(request.OauthID))
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            request.Mobile = AutoCorrectMobile(request.Mobile);

            // 增加模式校验：1-手机验证码 | 2-微信加密手机号
            // 手机验证码校验
            var mobileAndVCodeInvalid = string.IsNullOrWhiteSpace(request.Mobile) || string.IsNullOrWhiteSpace(request.VCode);
            // 微信加密手机号校验
            var encryptedDataInvalid = string.IsNullOrWhiteSpace(request.EncryptedData) || string.IsNullOrWhiteSpace(request.Iv);
            if (mobileAndVCodeInvalid && encryptedDataInvalid)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            // 非微信加密手机号模式 则选用手机号验证码模式（优先选用微信加密手机号模式）
            if (encryptedDataInvalid)
            {
                #region { 验证 手机验证码 }

                var reqCode = new VerSMSCodeRequest()
                {
                    MallID = request.MallID,
                    Mobile = request.Mobile,
                    VCode = request.VCode,
                    OauthID = request.OauthID,
                    SMSType = request.SMSType //SMSType.BindMobile
                };
                var resCode = await _CheckCode(reqCode);
                if (resCode.Code != CodeEnum.Success.GetValue())
                {
                    result.Code = resCode.Code;
                    result.Message = resCode.Message;
                    return result;
                }

                #endregion
            }
            else
            {
                #region { 获取微信加密手机号 }

                var reqPN = new Mc.OPService.ContractModel.WxMini.PhoneNunberAuthorRequest()
                {
                    MallID = request.MallID,
                    AppID = request.AppID,
                    Code = request.Code,
                    EncryptedData = request.EncryptedData,
                    Iv = request.Iv
                };
                var resPN = await Mc.OPService.Client.APIClient.GetInstance.GetPhoneNumberExtAsync(reqPN);
                if (resPN.Code != Mc.OPService.Code.CodeEnum.Success)
                {
                    result.Code = -1;
                    result.Message = resPN.Message;
                    return result;
                }

                request.InternationalMobileCode = resPN.Data.CountryCode;
                request.Mobile = resPN.Data.PurePhoneNumber;

                #endregion
            }

            //验证手机号是否存在User
            var reqUser = new CheckUserByMobileCModelRequest()
            {
                MallID = request.MallID,
                Mobile = request.Mobile,
                SNSType = request.SNSType
            };
            var resUser = await _CheckUserByMobile(reqUser);
            if (resUser.Code != CodeEnum.Success.GetValue())
            {
                result.Code = resUser.Code;
                result.Message = resUser.Message;
                return result;
            }
            if (resUser.Data != null)
            {
                result.Data.IsBindISV = resUser.Data.IsBindISV;
                result.Data.IsMobileHas = resUser.Data.IsMobileHas;
            }

            if (resUser.Data != null && result.Data.IsMobileHas)//如果手机号存在，判断手机号是否绑定微信
            {
                #region 获取用户昵称
                UserGetRequest reqGetUser1 = new UserGetRequest()
                {
                    MallID = request.MallID,
                    Mobile = request.Mobile
                };
                UserGetResponse resGetUser1 = Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUser(reqGetUser1);
                if (resGetUser1.Code == CodeEnum.Success.GetValue())
                {
                    result.Data.NickName = resGetUser1.Data.NickName;
                    result.Data.Mobile = resGetUser1.Data.Mobile;
                }
                #endregion
                if (result.Data.IsBindISV)//如果已经绑定微信
                {
                    result.Code = CodeEnum.UserMobileIsBindWX.GetValue();
                    result.Message = CodeEnum.UserMobileIsBindWX.GetDesc();
                    return result;
                }
                else//如果未绑定微信
                {
                    result.Code = CodeEnum.UserMobileIsBindUser.GetValue();
                    result.Message = CodeEnum.UserMobileIsBindUser.GetDesc();
                    return result;
                }
            }
            else//如果手机号不存在，则绑定手机号
            {
                var resBind = await _BindMobile(request.MallID, request.Mobile, request.OauthID, request.SNSType);
                if (resBind.Code != CodeEnum.Success.GetValue())
                {
                    result.Code = resBind.Code;
                    result.Message = resBind.Message;
                    return result;
                }
                result.Data.IsBindSucess = true;
            }

            #region 获取用户昵称
            UserGetRequest reqGetUser = new UserGetRequest()
            {
                MallID = request.MallID,
                Mobile = request.Mobile
            };
            UserGetResponse resGetUser = Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUser(reqGetUser);
            if (resGetUser.Code == CodeEnum.Success.GetValue())
            {
                result.Data.NickName = resGetUser.Data.NickName;
                result.Data.Mobile = resGetUser.Data.Mobile;
            }
            #endregion

            return result;
        }

        /// <summary>
        /// CheckAndBindMobile的加密接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        [Route("CheckAndBindMobile_Encrypt")]
        public async Task<BindMobileResponse> CheckAndBindMobile_Encrypt(BindMobileRequest request)
        {
            if (!string.IsNullOrEmpty(request.Mobile))
            {
                request.Mobile = request.Mobile.Decrypt();
            }
            var result = await CheckAndBindMobile(request);
            if (result.Data != null && !string.IsNullOrEmpty(result.Data.Mobile))
            {
                result.Data.Mobile = result.Data.Mobile.Encrypt();
            }
            return result;

        }


        /// <summary>
        /// 绑定手机号
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="mobile"></param>
        /// <param name="oauthID"></param>
        /// <returns></returns>
        private async Task<Models.ResponseModel> _BindMobile(long mallID, string mobile, string oauthID, SNSType snsType)
        {
            Models.ResponseModel result = new Models.ResponseModel();
            //验证参数
            if (mallID <= 0 || string.IsNullOrWhiteSpace(mobile) || string.IsNullOrWhiteSpace(oauthID))
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            //用户绑定手机号
            UserBindMobileRequest reqBind = new UserBindMobileRequest()
            {
                MallID = mallID,
                Mobile = mobile,
                OauthID = oauthID,
                SNSType = snsType,
                UID = UID,
            };
            var resBind = await Mc.ClientUser.Service.Client.APIClient.GetInstance.UserBindMobileAsync(reqBind);
            if (resBind.Code != CodeEnum.Success.GetValue())
            {
                result.Code = resBind.Code;
                result.Message = resBind.Message;
                return result;
            }
            return result;
        }
        #endregion

        /// <summary>
        /// 切换账号
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("changeaccount")]
        [CheckUserToken]
        public async Task<UserRegisterAndLoginResponse> ChangeAccount(UserRegisterAndLoginRequest request)
        {
            UserRegisterAndLoginResponse result = new UserRegisterAndLoginResponse();
            //是否支持切换账号
            GetMallConfigRequest reqMallConfig = new GetMallConfigRequest()
            {
                MallID = request.MallID
            };
            var resMC = Mc.Mall.Client.APIClient.GetInstance.GetMallConfig(reqMallConfig);
            if (resMC != null)
            {
                if (!resMC.Data.IsChangeAccount)
                {
                    result.Code = CodeEnum.NotChangeAccount.GetValue();
                    result.Message = CodeEnum.NotChangeAccount.GetDesc();
                    return result;
                }
            }

            request.Mobile = AutoCorrectMobile(request.Mobile);

            #region 获取手机号
            //获取手机号
            if (!string.IsNullOrWhiteSpace(request.EncryptedData) && !string.IsNullOrWhiteSpace(request.Iv))
            {
                Mc.OPService.ContractModel.WxMini.PhoneNunberAuthorRequest reqPN = new Mc.OPService.ContractModel.WxMini.PhoneNunberAuthorRequest()
                {
                    MallID = request.MallID,
                    AppID = request.AppID,
                    Code = request.Code,
                    EncryptedData = request.EncryptedData,
                    Iv = request.Iv
                };
                var resPN = await Mc.OPService.Client.APIClient.GetInstance.GetPhoneNumberExtAsync(reqPN);
                if (resPN.Code != Mc.OPService.Code.CodeEnum.Success)
                {
                    result.Code = -1;
                    result.Message = resPN.Message;
                    return result;
                }
                request.InternationalMobileCode = resPN.Data.CountryCode;
                request.Mobile = resPN.Data.PurePhoneNumber;
            }
            #endregion

            //如果当前账号与切换账号一致，则out
            if (request.CurMobile == request.Mobile)
            {
                result.Code = CodeEnum.UserPhoneIsRegistered.GetValue();
                result.Message = CodeEnum.UserPhoneIsRegistered.GetDesc();
                return result;
            }

            //新手机号是否存在用户
            UserGetRequest reqGetUser = new UserGetRequest()
            {
                MallID = request.MallID,
                Mobile = request.Mobile
            };
            var resGetUser = Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUser(reqGetUser);
            if (resGetUser.Code != CodeEnum.Success.GetValue())
            {
                result.Code = resGetUser.Code;
                result.Message = resGetUser.Message;
                if (resGetUser.Code == 311)
                {
                    result.Code = CodeEnum.UserMobileIsErr.GetValue();
                    result.Message = CodeEnum.UserMobileIsErr.GetDesc();
                }
                return result;
            };

            var wxOpenID = request.WeChatOpenID;
            if (string.IsNullOrWhiteSpace(wxOpenID))
            {
                GetUserSNSInfoRequest reqGetUserSNSInfo = new GetUserSNSInfoRequest()
                {
                    MallID = request.MallID,
                    UserID = UID
                };
                var resGetUserUserSNSInfo = Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserSNSInfo(reqGetUserSNSInfo);
                if (resGetUserUserSNSInfo.Code == CodeEnum.Success.GetValue())
                {
                    wxOpenID = resGetUserUserSNSInfo.Data.OpenID;
                }
            }

            request.UserID = UID;
            request.WeChatOpenID = wxOpenID;
            result = await LoginV3ForChangeAccount(request);

            return result;
        }

        /// <summary>
        /// 切换账号
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("changeaccount_Encrypt")]
        [CheckUserToken]
        public async Task<UserRegisterAndLoginResponse> ChangeAccount_Encrypt(UserRegisterAndLoginRequest request)
        {
            if (!string.IsNullOrEmpty(request.Mobile))
            {
                request.Mobile = request.Mobile.Decrypt();
            }
            if (!string.IsNullOrEmpty(request.CurMobile))
            {
                request.CurMobile = request.CurMobile.Decrypt();
            }
            var result = await ChangeAccount(request);
            if (result.Data != null && !string.IsNullOrEmpty(result.Data.Mobile))
            {
                result.Data.Mobile = result.Data.Mobile.Encrypt();
            }
            return result;
        }
        /// <summary>
        /// 获取轻用户的UID
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("GetLightUID")]
        public GetLightUIDResponse GetLightUID(GetLightUIDRequest request)
        {
            GetLightUIDResponse result = new GetLightUIDResponse();
            request.AppType = request.AppType != 0 ? request.AppType : DataSource.MiniWeixin;
            return Mc.ClientUser.Service.Client.APIClient.GetInstance.GetLightUID(request);

        }

        #region 获取小程序中的手机号并注册登录
        /// <summary>
        /// 获取小程序中的手机号并注册登录
        /// </summary>
        /// <param name="request"></param>
        [HttpPost]
        [Route("LoginByMobile")]
        public async Task<UserRegisterAndLoginResponse> LoginByMobile(UserRegisterAndLoginRequest request)
        {
            UserRegisterAndLoginResponse result = new UserRegisterAndLoginResponse();
            result.Data = new UserRegisterAndLoginCModel();

            if (request != null)
            {
                request.Mobile = AutoCorrectMobile(request.Mobile);
            }

            #region 获取手机号
            //获取手机号
            if (string.IsNullOrWhiteSpace(request.Mobile) && !string.IsNullOrWhiteSpace(request.EncryptedData) && !string.IsNullOrWhiteSpace(request.Iv))
            {
                Mc.OPService.ContractModel.WxMini.PhoneNunberAuthorRequest reqPN = new Mc.OPService.ContractModel.WxMini.PhoneNunberAuthorRequest()
                {
                    MallID = request.MallID,
                    AppID = request.AppID,
                    Code = request.Code,
                    EncryptedData = request.EncryptedData,
                    Iv = request.Iv
                };
                var resPN = await Mc.OPService.Client.APIClient.GetInstance.GetPhoneNumberExtAsync(reqPN);
                if (resPN.Code != Mc.OPService.Code.CodeEnum.Success)
                {
                    result.Code = -1;
                    result.Message = resPN.Message;
                    return result;
                }
                request.InternationalMobileCode = resPN.Data.CountryCode;
                request.Mobile = resPN.Data.PurePhoneNumber;
            }
            #endregion

            #region 国际手机号区号
            //国际手机号区号
            GetMallConfigRequest reqMallConfig = new GetMallConfigRequest()
            {
                MallID = request.MallID
            };
            var resMallConfig = Mc.Mall.Client.APIClient.GetInstance.GetMallConfig(reqMallConfig);
            bool isInternationalMobileCode = false;
            List<long> internationalMobileCodeIDList = new List<long>();
            if (resMallConfig.Code == CodeEnum.Success.GetValue())
            {
                isInternationalMobileCode = resMallConfig.Data.IsInternationalMobileNumber;
                internationalMobileCodeIDList = resMallConfig.Data.InternationalMobileIDList;
            }

            //如果支持国际手机号区号，则根据IDlist获取国际手机号区号List
            //从微信授权登录处如果拿出手机号对应区号如果不在接口获取的该商场支持地区范围内时，提示提示：暂不支持该地区手机号登录/注册
            if (isInternationalMobileCode && !string.IsNullOrWhiteSpace(request.InternationalMobileCode))
            {
                GetInterMobileCodeRequest reqIMC = new GetInterMobileCodeRequest()
                {
                    IDList = internationalMobileCodeIDList
                };
                var resIMC = Mc.Mall.Client.APIClient.GetInstance.GetInterMobileCodeSynchronize(reqIMC);
                if (resIMC.Code == 1 && resIMC.Data != null)
                {
                    List<InternationalMobileCodeModel> imcList = resIMC.Data;
                    List<InternationalMobileCodeModel> imcModelList = imcList.Where(t => t.Code == request.InternationalMobileCode).ToList();
                    if (imcModelList == null || imcModelList.Count <= 0)
                    {
                        result.Code = CodeEnum.DataIsNull.GetValue();
                        result.Message = CodeEnum.DataIsNull.GetDesc();
                        return result;
                    }
                    if (!string.IsNullOrWhiteSpace(request.AppID) && !string.IsNullOrWhiteSpace(request.Code) && !string.IsNullOrWhiteSpace(request.Mobile) && request.Mobile.IndexOf("-") < 0 && request.InternationalMobileCode != "86")
                    {
                        request.Mobile = request.InternationalMobileCode + "-" + request.Mobile;
                    }
                }
            }
            #endregion
            #region GetUser 
            long mobileUserID = 0;
            UserGetRequest reqUser = new UserGetRequest()
            {
                MallID = request.MallID,
                Mobile = request.Mobile
            };
            var user = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(reqUser);
            if (user != null && user.Data != null && user.Data.ID > 0)
            {
                mobileUserID = user.Data.ID;
            }
            #endregion

            #region PostUser
            if (mobileUserID == 0)
            {
                UserPostRequestV2 reqUserP = new UserPostRequestV2()
                {
                    UserPostCModel = new UserPostCModel()
                    {
                        MallID = request.MallID,
                        Mobile = request.Mobile,
                    }
                };
                var resUser = Mc.ClientUser.Service.Client.APIClient.GetInstance.PostUser(reqUserP);
                if (resUser.Code != CodeEnum.Success.GetValue())
                {
                    result.Code = resUser.Code;
                    result.Message = resUser.Message;
                    return result;
                }
            }
            #endregion

            #region Login
            Mc.ClientUser.Service.ContractModel.LoginForThirdRequest reqLogin = new Mc.ClientUser.Service.ContractModel.LoginForThirdRequest()
            {
                MallID = request.MallID,
                Mobile = request.Mobile
            };
            var resLogin = Mc.ClientUser.Service.Client.APIClient.GetInstance.LoginForThird(reqLogin);
            if (resLogin.Code != CodeEnum.Success.GetValue())
            {
                result.Code = resLogin.Code;
                result.Message = resLogin.Message;
                return result;
            }
            #endregion
            result.Data = ModelConverter.ConvertObject<UserLoginCModel, UserRegisterAndLoginCModel>(resLogin.Data);
            return result;
        }
        #endregion

        #region { 校验OpenID是否能从OP正确获取信息 }
        /// <summary>
        /// 校验OpenID是否能从OP正确获取信息
        /// </summary>
        /// <param name="openId"></param>
        /// <param name="mallId"></param>
        /// <returns>true：校验正确，false:校验不正确</returns>
        public async Task<bool> IsValidOpenIdAsync(string openId, long mallId)
        {
            var request = new Mc.OPService.ContractModel.BaseUserInfoRequest
            {
                OpenID = openId,
                MallID = mallId,
                PlatForm = Mc.OPService.Enum.PlatForm.WeiXin
            };
            var response = await Mc.OPService.Client.APIClient.GetInstance.GetBaseUserInfoAsync(request);
            return response?.Code == Mc.OPService.Code.CodeEnum.Success;
        }
        #endregion

        #region { 自动纠输入字符串（null字符串处理） }

        /// <summary>
        /// 自动纠正手机号（null字符串处理）
        /// </summary>
        /// <param name="mobile"></param>
        /// <returns></returns>
        private string AutoCorrectMobile(string mobile)
        {
            if (string.IsNullOrWhiteSpace(mobile))
            {
                return string.Empty;
            }

            if (mobile.ToLower() == "null")
            {
                return string.Empty;
            }

            return mobile;
        }

        /// <summary>
        /// 自动纠正前端字符串（null、undefined字符串处理）
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        private string AutoCorrectValue(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return string.Empty;
            }

            if (string.Equals(value, DEFAULT_VALUE_NULL, StringComparison.OrdinalIgnoreCase))
            {
                return string.Empty;
            }

            if (string.Equals(value, DEFAULT_VALUE_UNDEFINED, StringComparison.OrdinalIgnoreCase))
            {
                return string.Empty;
            }

            return value;
        }

        /// <summary>
        /// 前端错误默认空值字符串(null)
        /// </summary>
        private const string DEFAULT_VALUE_NULL = "null";

        /// <summary>
        /// 前端错误默认空值字符串(undefined)
        /// </summary>
        private const string DEFAULT_VALUE_UNDEFINED = "undefined";

        #endregion
    }
}