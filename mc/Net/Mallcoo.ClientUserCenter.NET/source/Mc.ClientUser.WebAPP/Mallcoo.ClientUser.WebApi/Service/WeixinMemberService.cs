using Google.Protobuf.WellKnownTypes;
using Mallcoo.ClientUser.WebApi.RiskCenter;
using Mallcoo.ClientUser.WebApi.TDIdentify;
using Mc.ClientUser.API.Business;
using Mc.ClientUser.API.Business.Cache;
using Mc.ClientUser.API.ContractModel;
using Mc.ClientUser.API.ContractModel.RiskCenter.Model;
using Mc.ClientUser.API.HostCore.Models;
using Mc.ClientUser.API.HostCore.Models.Alipay;
using Mc.ClientUser.API.HostCore.Util;
using Mc.ClientUser.API.Repository;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Service.ContractModel;
using Mc.Mall.Code;
using MallCoo.Framework.MongoDB;
using MongoDB.Driver;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using DataSource = Mc.Mall.Enum.DataSource;
using PlatForm = Mc.OPService.Enum.PlatForm;
using SNSType = Mc.Mall.Enum.SNSType;
using Status = Mc.Mall.Enum.Status;

namespace Mc.ClientUser.API.HostCore
{
    /// <summary>
    /// 微信会员卡服务
    /// </summary>
    public class WeixinMemberService : IWeixinMemberService
    {
        private readonly SNSType _snsTypeDefault;
        private readonly PlatForm _plateFormDefault;
        private readonly DataSource _dataSourceDefault;

        private readonly IMallConfigRepo _mallConfigRepo;
        private readonly IOPServiceProxy _opServiceProxy;
        private readonly IUserServiceProxy _userServiceProxy;
        private readonly GraphicVcodeBusiness gvBusiness;
        private readonly RiskDispositionService riskDispositionService;

        public WeixinMemberService(IOPServiceProxy opServiceProxy = null
            , IUserServiceProxy userServiceProxy = null
            , IMallConfigRepo mallConfigRepo = null)
        {
            _snsTypeDefault = SNSType.WeiXin;
            _plateFormDefault = PlatForm.WeiXin;
            _dataSourceDefault = DataSource.WeixinCard;

            _mallConfigRepo = mallConfigRepo ?? RepositoryContainer.Resolve<MallConfigRepo>();
            _opServiceProxy = opServiceProxy ?? new OPServiceProxy(_plateFormDefault);
            _userServiceProxy = userServiceProxy ?? new UserServiceProxy(_snsTypeDefault);
            gvBusiness = new GraphicVcodeBusiness();
            riskDispositionService = new RiskDispositionService();
        }

        #region { 授权信息 }

        public async Task<EnvelopeResult> AutoIntegralAuthAsync(AutoIntegralAuthRequest request)
        {
            var result = EnvelopeResult.Empty();
            if (request.IsInvalid())
            {
                return result.With(CodeEnum.ParamsError);
            }

            if (request.AuthCode.IsFalsy())
            {
                return result.With(CodeEnum.ParamsError.GetValue(), $"{CodeEnum.ParamsError.GetDesc()}: AuthCode必填，否则无法激活用户授权");
            }

            var proxyResult = await _userServiceProxy.SaveAutoIntegralAuthAsync(request.MallID, request.AppID, request.UID, request.OpenID);
            return result.With(proxyResult);
        }

        public async Task<EnvelopeResult<AutoIntegralQueryData>> AutoIntegralQueryAsync(AutoIntegralQueryRequest request)
        {
            var result = EnvelopeResult<AutoIntegralQueryData>.Empty();
            if (request.IsInvalid())
            {
                return result.With(CodeEnum.ParamsError);
            }

            result.Data.IsAuthorized = await _userServiceProxy.IsAutoIntegralAuthAsync(request.MallID, request.AppID, request.OpenID);
            return result.WithOK();
        }

        /// <summary>
        /// 微信会员卡信息Repo
        /// </summary>
        private static WxMemberUserSNSInfoRepo _wxMemberUserSNSInfoRepo => RepositoryContainer.Resolve<WxMemberUserSNSInfoRepo>();

        /// <summary>
        /// 微信openid与小程序openid关联表
        /// </summary>
        private static WXOpenidAndMimiRepo _wXOpenidAndMimiRepo => RepositoryContainer.Resolve<WXOpenidAndMimiRepo>();
        #endregion

        #region { 获取微信会员卡配置 }

        /// <summary>
        /// 获取支付宝开卡配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<EnvelopeResult<WxMemberCardConfigModel>> GetConfigAsync(GetWxMemberCardConfigRequest request)
        {
            var result = EnvelopeResult<WxMemberCardConfigModel>.Empty();
            if (request.MallID.IsFalsy())
            {
                return result.With(CodeEnum.ParamsError);
            }

            var response = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetWxMemberCardConfigAsync(request);
            if (response.IsNotSuccess())
            {
                return result.With(response);
            }

            result.Data = response.Data;
            return result.WithOK();
        }

        #endregion

        #region { 用户登录 }

        /// <summary>
        /// 用户登录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<EnvelopeResult<WxMemberLoginData>> LoginAsync(WxMemberLoginRequest request, bool isv2 = false, bool isTd = false)
        {
            var result = EnvelopeResult<WxMemberLoginData>.Empty();
            if (request.IsInvalid())
            {
                return result.With(CodeEnum.ParamsError);
            }

            //查询用户微信开卡信息(5分钟内创建时间有效)
            var wxInfo = await _wxMemberUserSNSInfoRepo.GetAsync(t => t.MiniOpenID == request.MiniOpenID
            && t.MallID == request.MallID
            && t.Status == Status.Normal
            && t.UpdateTime > DateTime.Now.AddMinutes(-5),
            readPreference: ReadPreference.PrimaryPreferred);
            if (wxInfo == null)
            {
                return result.WithOK();
            }

            //查询用户与会员信息
            var userForOpenRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserForOpenAsync(new GetUserForOpenRequest()
            {
                MallID = request.MallID,
                Mobile = wxInfo.Mobile,
                MallCardSNStype = SNSType.WeiXin
            });
            UserCModelForOpen userCModelForOpen = null;
            if(userForOpenRes !=null && userForOpenRes.Data!=null)
            {
                userCModelForOpen = userForOpenRes.Data;
            }
            dynamic userinfoDyn = new JObject();

            result.Data = new WxMemberLoginData();
            result.Data.Mobile = wxInfo.Mobile;
            if (wxInfo.OpenCardFieldList?.Count > 0)
            {
                result.Data.OpenCardFieldList = new System.Collections.Generic.List<WxMemberOpenCardFieldModel>();
                wxInfo.OpenCardFieldList.ForEach(t =>
                {
                    if (t.Name.Equals("USER_FORM_FLAG_MOBILE"))
                    {
                        result.Data.OpenCardFieldList.Add(new WxMemberOpenCardFieldModel()
                        {
                            Name = "Mobile",
                            Value = t.Value
                        });
                    }
                    if (t.Name.Equals("USER_FORM_FLAG_SEX"))
                    {
                        var genderValue = "";
                        if (t.Value.Equals("男"))
                        {
                            genderValue = "1";
                        }
                        else if (t.Value.Equals("女"))
                        {
                            genderValue = "2";
                        }
                        result.Data.OpenCardFieldList.Add(new WxMemberOpenCardFieldModel()
                        {
                            Name = "Gender",
                            Value = genderValue
                        });

                        if (userCModelForOpen != null && (!userCModelForOpen.Gender.HasValue || userCModelForOpen.Gender == Mall.Enum.GenderType.Unknown))
                        {
                            userinfoDyn.Gender = genderValue;
                        }
                    }
                    if (t.Name.Equals("USER_FORM_FLAG_NAME"))
                    {
                        result.Data.OpenCardFieldList.Add(new WxMemberOpenCardFieldModel()
                        {
                            Name = "UserName",
                            Value = t.Value
                        });
                        if (userCModelForOpen != null && string.IsNullOrEmpty(userCModelForOpen.UserName))
                        {
                            userinfoDyn.UserName = t.Value;
                        }
                    }
                    if (t.Name.Equals("USER_FORM_FLAG_BIRTHDAY"))
                    {
                        result.Data.OpenCardFieldList.Add(new WxMemberOpenCardFieldModel()
                        {
                            Name = "Birthday",
                            Value = t.Value
                        });
                        if (userCModelForOpen != null && !userCModelForOpen.Birthday.HasValue)
                        {
                            userinfoDyn.Birthday = t.Value;
                        }
                    }
                    if (t.Name.Equals("USER_FORM_FLAG_ADDRESS"))
                    {
                        result.Data.OpenCardFieldList.Add(new WxMemberOpenCardFieldModel()
                        {
                            Name = "Address",
                            Value = t.Value
                        });
                        if (userCModelForOpen != null && string.IsNullOrEmpty(userCModelForOpen.Address))
                        {
                            userinfoDyn.Address = t.Value;

                        }
                    }
                    if (t.Name.Equals("USER_FORM_FLAG_EMAIL"))
                    {
                        result.Data.OpenCardFieldList.Add(new WxMemberOpenCardFieldModel()
                        {
                            Name = "Email",
                            Value = t.Value
                        });
                        if (userCModelForOpen != null && string.IsNullOrEmpty(userCModelForOpen.Email))
                        {
                            userinfoDyn.Email = t.Value;
                        }
                    }
                    if (t.Name.Equals("USER_FORM_FLAG_CITY"))
                    {
                        result.Data.OpenCardFieldList.Add(new WxMemberOpenCardFieldModel()
                        {
                            Name = "City",
                            Value = t.Value
                        });
                    }
                });
            }

            if (userForOpenRes.IsNotSuccess())
            {
                //没有查询到用户
                if (userForOpenRes.Code == CodeEnum.UserIsNull.GetValue())
                {
                    if (isv2 || request.UseRiskControl)
                    {
                        #region 2. 获取微信公众号OpenId

                        OPService.ContractModel.UserTokenPostRequest reqToken = new OPService.ContractModel.UserTokenPostRequest()
                        {
                            MallID = request.MallID,
                            PlatForm = Mc.OPService.Enum.PlatForm.WeiXin,
                            code = request.AuthCode,
                        };
                        var resToken = await Mc.OPService.Client.APIClient.GetInstance.GetUserTokenAsync(reqToken);
                        //根据access_token 获取用户信息
                        if (resToken.Code == Mc.OPService.Code.CodeEnum.Success && resToken.Data != null)
                        {
                            //string openId = string.Empty;
                            request.OpenID = resToken.Data.openid;
                            // 修复微信会员卡新注册用户未绑定OpenId问题
                            await WeixinMemberCache.Instance.SetOpenIdByMiniOpenIdAsync(request.MallID, request.MiniOpenID, resToken.Data.openid);
                        }
                        #endregion
                    }

                    return result.WithOK();
                }

                return result.With(userForOpenRes);
            }

            if (userForOpenRes.Data.SyncState != SyncState.Success)
            {
                if (isv2 || request.UseRiskControl)
                {
                    #region 2. 获取微信公众号OpenId

                    OPService.ContractModel.UserTokenPostRequest reqToken = new OPService.ContractModel.UserTokenPostRequest()
                    {
                        MallID = request.MallID,
                        PlatForm = Mc.OPService.Enum.PlatForm.WeiXin,
                        code = request.AuthCode,
                    };
                    var resToken = await Mc.OPService.Client.APIClient.GetInstance.GetUserTokenAsync(reqToken);
                    //根据access_token 获取用户信息
                    if (resToken.Code == Mc.OPService.Code.CodeEnum.Success && resToken.Data != null)
                    {
                        //string openId = string.Empty;
                        request.OpenID = resToken.Data.openid;
                        // 修复微信会员卡新注册用户未绑定OpenId问题
                        await WeixinMemberCache.Instance.SetOpenIdByMiniOpenIdAsync(request.MallID, request.MiniOpenID, resToken.Data.openid);
                    }
                    #endregion
                }

                result.Data.SyncState = userForOpenRes.Data.SyncState;
                return result.WithOK();
            }


            //先登录拦截，再消耗authcode
            UserRiskControlUtil.InterceptLogin(request.MallID, wxInfo.Mobile, (int)SNSType.WeChatMiniProgram, true);

            //风控中心验证
            int verifyType = 1;
            if (request.UseRiskControl)
            {
                var riskParam = new RiskCheckParam();
                riskParam.MallId = request.MallID;
                riskParam.UserId = userCModelForOpen != null ? userCModelForOpen.UID.ToString() : "";
                riskParam.Phone = wxInfo.Mobile;
                riskParam.BusinessScene = "LOGIN_ONE_CLICK";
                var checkRiskV2Res = await riskDispositionService.CheckRiskV2(riskParam, request.RiskVerifyDto, 1);
                verifyType = checkRiskV2Res != null && checkRiskV2Res.Data != null ? checkRiskV2Res.Data.VerifyType : 1;
            }
            if (isv2 || request.UseRiskControl)
            {
                #region 2. 获取微信公众号OpenId
                OPService.ContractModel.UserTokenPostRequest reqToken = new OPService.ContractModel.UserTokenPostRequest()
                {
                    MallID = request.MallID,
                    PlatForm = Mc.OPService.Enum.PlatForm.WeiXin,
                    code = request.AuthCode,
                };
                var resToken = Mc.OPService.Client.APIClient.GetInstance.GetUserToken(reqToken);

                //根据access_token 获取用户信息
                if (resToken.Code != Mc.OPService.Code.CodeEnum.Success)
                {
                    return result.With(resToken.Code.GetValue(), resToken.Message);
                }
                if (resToken.Data == null)
                {
                    return result.With(CodeEnum.DataIsNull.GetValue(), "登录信息异常，请重试");
                }
                //string openId = string.Empty;
                request.OpenID = resToken.Data.openid;
                #endregion
                // 修复微信会员卡新注册用户未绑定OpenId问题
                await WeixinMemberCache.Instance.SetOpenIdByMiniOpenIdAsync(request.MallID, request.MiniOpenID, request.OpenID);
            }

            //铜盾风险验证
            if (isTd)
            {
                var nickName = userCModelForOpen != null ? userCModelForOpen.NickName : "";
                var birthDay = userCModelForOpen != null ? userCModelForOpen.Birthday : null;
                TDIdentifyUtil.Intercept(request.MallID, wxInfo.Mobile, 2, userCModelForOpen != null ? userCModelForOpen.UserCreateTime : DateTime.Now,nickName:nickName,birthDay:birthDay);
            }
           
            //存在用户以及会员进行登录
            var loginRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.LoginWxMiniAsync(new LoginWxMiniRequest()
            {
                MallID = request.MallID,
                Mobile = wxInfo.Mobile,
                MiniOpenID = request.MiniOpenID,
                OpenID = request.OpenID,
                LightUID = request.LightUID,
                MiniAppID = request.MiniAppID,
                IP=request.IP
            });

            if (loginRes.IsNotSuccess())
            {
                return result.With(loginRes);
            }

            //更新成功则修改用户信息
            await Mc.ClientUser.Service.Client.APIClient.GetInstance.PostUserAsync(new UserPostRequestV2()
            {
                ModifySource = 2,
                UserInfo = JsonConvert.SerializeObject(userinfoDyn),
                UserPostCModel = new UserPostCModel() { ID = loginRes.Data.UID, MallID = loginRes.Data.MallID }
            });

            result.Data.MallID = loginRes.Data.MallID;
            result.Data.UserID = loginRes.Data.UID;
            result.Data.Token = loginRes.Data.Token;
            result.Data.ProjectType = loginRes.Data.ProjectType;
            //result.Data.Mobile = loginRes.Data.Mobile;
            result.Data.IsMember = true;

            if (request.UseRiskControl && verifyType==1)
            {
                await riskDispositionService.NotifyAllowed(request.MallID, wxInfo.Mobile);
            }

            return result.WithOK();
        }

        /// <summary>
        /// 用户登录（通过AuthCode进行登录，修复了openid泄漏的风险）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<EnvelopeResult<WxMemberLoginData>> LoginV2Async(WxMemberLoginRequestV2 request, bool isTd = false,bool checkSlide=false)
        {
            var result = EnvelopeResult<WxMemberLoginData>.Empty();
            if (request.IsInvalid())
            {
                return result.With(CodeEnum.ParamsError);
            }

            string miniOpenId = string.Empty;
            #region AuthCode换OpenId/MiniOpenID的转换


            #region 1. 获取微信小程序OpenID
            var liteAppRes = await Mallcoo.LiteApp.API.Client.Std.LiteAppServiceClient.GetInstance.GetWxMiniIdentityAsync(
                new Mallcoo.LiteApp.Service.ContractModel.Std.DTO.WxMiniIdentityRequest()
                {
                    AppId = request.MiniAppID,
                    MallId = request.MallID,
                    AuthCode = request.MiniAuthCode,
                });
            if (liteAppRes.Code != Mallcoo.LiteApp.Code.Std.ApiReponseCode.Success)
            {
                return result.With(liteAppRes.Code.GetValue(), liteAppRes.Message);
            }

            if (liteAppRes.Data == null)
            {
                return result.With(CodeEnum.DataIsNull.GetValue(), "登录信息异常，请重试");
            }

            miniOpenId = liteAppRes.Data.OpenId;

            #endregion

            //因为authCode只能消耗一次，而回调存在延迟，所以需要提前判断sns绑定是否存在
            var wxInfo = await _wxMemberUserSNSInfoRepo.GetAsync(t => t.MiniOpenID == miniOpenId
                               && t.MallID == request.MallID
                               && t.Status == Status.Normal
                               && t.UpdateTime > DateTime.Now.AddMinutes(-5),
                                readPreference: ReadPreference.PrimaryPreferred);
            if (wxInfo == null)
            {
                //返回code=1，交由前端去重试
                return result.WithOK();
            }

            #endregion

            //图形验证码
            var isRiskVerifyProcess=request.UseRiskControl && request.RiskVerifyDto!=null && request.RiskVerifyDto.VerifySlideTokenCRequest!=null;//如果是风控中心需要复核时，原始的京东验证码已经在前一次请求时验证过，这一步再次验证肯定会失败，所以可以忽略验证，交由复核核验来验证
            if (checkSlide && !isRiskVerifyProcess)
            {
                if (request.VerifySlideTokenCRequest != null)
                {
                    //尝试获取IP
                    request.VerifySlideTokenCRequest.IP = GetIPUtil.GetUserIPByDefault(request.VerifySlideTokenCRequest.IP);
                }

                var resVC = await gvBusiness.CheckClientPlat(request.MallID, request.Keyword, request.Scene, request.GraphicVCode, request.GraphicType, request.VerifySlideTokenCRequest);
                if (resVC.Code != CodeEnum.Success.GetValue())
                {
                    //var result = EnvelopeResult<WxMemberLoginData>.Empty();
                    return result.With(resVC.Code, resVC.Message);
                }
            }

            return await LoginAsync(new WxMemberLoginRequest()
            {
                Header=request.Header,
                MallID=request.MallID,
                MiniOpenID= miniOpenId,
                MiniAppID=request.MiniAppID,
                LightUID=request.LightUID,
                AuthCode=request.AuthCode,
                UseRiskControl=request.UseRiskControl,
                RiskVerifyDto=request.RiskVerifyDto,
                IP= GetIPUtil.GetUserIPByDefault(request.IP)
            },true,isTd: isTd); 
        }

        #endregion

        #region {开卡}
        /// <summary>
        /// 开卡
        /// </summary>
        /// <param name="req"></param>
        /// <returns></returns>
        public async Task<EnvelopeResult<OpenOrBindCardCModel>> OpenOrBindCardAsync(WxMemberOpenCardRequest req, bool useComponent = true, bool isTd = false)
        {
            var result = EnvelopeResult<OpenOrBindCardCModel>.Empty();

            // 同 MiniOpenID+MallID 可能因换模板/换卡残留多条 Normal；取最近更新的一条，避免误用旧手机号开卡（307）
            var wxInfo = await _wxMemberUserSNSInfoRepo.GetAsync(
                t => t.MiniOpenID == req.MiniOpenID && t.MallID == req.MallID && t.Status == Status.Normal,
                sortExp: t => t.UpdateTime,
                sortType: SortType.Descending,
                readPreference: ReadPreference.PrimaryPreferred);
            if (wxInfo == null)
            {
                return result.With(CodeEnum.UserIsNullForLogin);
            }

            if (string.IsNullOrWhiteSpace(wxInfo.Mobile))
            {
                return result.With(CodeEnum.ParamsError);
            }

            var request = new ContractModel.MallCardPostRequest()
            {
                MallID = req.MallID,
                DataSource = req.DataSource,
                mcSetting = req.userInfo,
                OauthID = req.OpenID,
                MiniOpenID = req.MiniOpenID,
                MiniAppID = req.MiniAppID,
                SNSType = SNSType.WeiXin,
                Access_Token = "",
                Mobile = wxInfo.Mobile,
                RefID = req.RefID,
                IsChangeCard = req.IsChangeCard,
                BusinessSourceID = req.BusinessSourceID,
                BusinessSourceData = req.BusinessSourceData,
                UnionID = req.UnionID,
                InvitedUID = req.InvitedUID
            };

            try
            {
                request.OauthID = Mc.Web.Util.XSSHelper.XSSFilter(request.OauthID);
                request.BusinessSourceData = Web.Util.XSSHelper.XSSFilter(request.BusinessSourceData);
                request.mcSetting = Web.Util.XSSHelper.XSSFilter(request.mcSetting);
                JsonConvert.DeserializeObject<MallCardCModelV2>(request.mcSetting);
            }
            catch (Exception ex)
            {
                return result.With(CodeEnum.ParamsError);
            }

            request.UID = wxInfo.UserID;
            UserRiskControlUtil.InterceptRegister(req.MallID, wxInfo.Mobile, (int)SNSType.WeChatMiniProgram, useComponent);
            //铜盾风险验证
            if (isTd)
            {
                TDIdentifyUtil.Intercept(request.MallID, wxInfo.Mobile, 1, DateTime.Now);
            }
            //风控中心验证
            int verifyType = 1;
            if (req.UseRiskControl)
            {
                var riskParam = new RiskCheckParam();
                riskParam.MallId = req.MallID;
                riskParam.UserId = wxInfo.UserID.ToString();
                riskParam.Phone = wxInfo.Mobile;
                riskParam.BusinessScene = "LOGIN_ONE_CLICK";
                var checkRiskV2Res = await riskDispositionService.CheckRiskV2(riskParam, req.RiskVerifyDto, 1);

                verifyType = checkRiskV2Res != null && checkRiskV2Res.Data != null ? checkRiskV2Res.Data.VerifyType : 1;
            }

            var resMC = await ModifyMallCardAsync(request, req.IP);
            if (resMC.IsNotSuccess())
            {
                return result.With(resMC);
            }

            UserRiskControlUtil.InterceptLogin(req.MallID, wxInfo.Mobile, (int)SNSType.WeChatMiniProgram, useComponent);
            //铜盾风险验证
            if (isTd)
            {
                var userResult = await Service.Client.APIClient.GetInstance.GetUserAsync(new UserGetRequest()
                {
                    Header = request.Header,
                    MallID = request.MallID,
                    UID = request.UID
                });
                string nickName = string.Empty;
                DateTime? birthDay = null;
                if (userResult.IsSuccess() && userResult.Data != null)
                {
                    nickName = userResult.Data.NickName;
                    birthDay = userResult.Data.Birthday;
                }

                TDIdentifyUtil.Intercept(request.MallID, wxInfo.Mobile, 2, DateTime.Now, nickName: nickName, birthDay: birthDay);
            }
            //存在用户以及会员进行登录
            var loginRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.LoginWxMiniAsync(new LoginWxMiniRequest()
            {
                MallID = request.MallID,
                Mobile = wxInfo.Mobile,
                MiniOpenID = request.MiniOpenID,
                MiniAppID = request.MiniAppID,
                OpenID = request.OauthID,
                LightUID = req.LightUID,
                IP=req.IP
            });

            if (loginRes.IsNotSuccess())
            {
                return result.With(loginRes);
            }

            result.Data.UID = resMC.Data.UID;
            result.Data.Token = resMC.Data.Token;
            result.Data.ProjectType = resMC.Data.ProjectType;

            if (req.UseRiskControl && verifyType == 1)
            {
                await riskDispositionService.NotifyAllowed(request.MallID, wxInfo.Mobile);
            }

            // 注册成功后返回的积分
            var reqBonus = new GetGainByBonusActionRquest()
            {
                MallID = request.MallID,
                BonusAction = BonusAction.NewUser
            };
            var resBonus = await Service.Client.APIClient.GetInstance.GetGainByBonusActionAsync(reqBonus);
            if (resBonus.IsNotSuccess() && resBonus.Code != 1002)
            {
                return result.With(resBonus);
            }

            result.Data.Bonus = resBonus.Data;
            return result.WithOK();
        }

        /// <summary>
        /// 开卡（通过AuthCode进行登录，修复了openid泄漏的风险）
        /// </summary>
        /// <param name="req"></param>
        /// <returns></returns>
        public async Task<EnvelopeResult<OpenOrBindCardCModel>> OpenOrBindCardV2Async(WxMemberOpenCardRequestV2 request, bool isTd = false)
        {
            var result = EnvelopeResult<OpenOrBindCardCModel>.Empty();
            if (request.IsInvalid())
            {
                return result.With(CodeEnum.ParamsError);
            }

            string miniOpenId = "";
            #region 1. 获取微信小程序OpenID
            var liteAppRes = await Mallcoo.LiteApp.API.Client.Std.LiteAppServiceClient.GetInstance.GetWxMiniIdentityAsync(
                new Mallcoo.LiteApp.Service.ContractModel.Std.DTO.WxMiniIdentityRequest()
                {
                    AppId = request.MiniAppID,
                    MallId = request.MallID,
                    AuthCode = request.MiniAuthCode,
                });
            if (liteAppRes.Code != Mallcoo.LiteApp.Code.Std.ApiReponseCode.Success)
            {
                return result.With(liteAppRes.Code.GetValue(), liteAppRes.Message);
            }

            if (liteAppRes.Data == null)
            {
                return result.With(CodeEnum.DataIsNull.GetValue(), "登录信息异常，请重试");
            }
            miniOpenId = liteAppRes.Data.OpenId;
            #endregion

            //2. 获取微信公众号的openid
            var wxmini = await _wXOpenidAndMimiRepo.GetAsync(t => t.MallID == request.MallID && t.MiniOpenID == miniOpenId && t.Status == Status.Normal, readPreference: ReadPreference.PrimaryPreferred);
            string openId= wxmini!=null? wxmini.OpenID : null;
            if (string.IsNullOrWhiteSpace(openId))
            {
               openId = await WeixinMemberCache.Instance.GetOpenIdByMiniOpenIdAsync(request.MallID, miniOpenId);
            }

            return await OpenOrBindCardAsync(new WxMemberOpenCardRequest()
            {
                Header = request.Header,
                MallID = request.MallID,
                OpenID = openId,
                MiniOpenID = miniOpenId,
                MiniAppID = request.MiniAppID,
                
                userInfo=request.userInfo,
                RefID = request.RefID,
                IsChangeCard = request.IsChangeCard,
                AccessToken = request.AccessToken,
                DataSource = request.DataSource,
                BusinessSourceID = request.BusinessSourceID,
                BusinessSourceData = request.BusinessSourceData,
                LightUID = request.LightUID,
                UnionID = request.UnionID,
                InvitedUID = request.InvitedUID,
                UseRiskControl=request.UseRiskControl,
                RiskVerifyDto=request.RiskVerifyDto,
                IP = GetIPUtil.GetUserIPByDefault(request.IP)
            },true,isTd:isTd);
        }

        /// <summary>
        /// 开通会员卡信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private async Task<EnvelopeResult<ContractModel.UserLoginCModel>> ModifyMallCardAsync(ContractModel.MallCardPostRequest request,string ip)
        {
            var result = EnvelopeResult<ContractModel.UserLoginCModel>.Empty();
            //验证用户是否已经存在会员
            var getUserRequest = new UserGetRequest
            {
                MallID = request.MallID
            };
            if (request.UID.IsTruthy())
            {
                getUserRequest.UID = request.UID;
            }
            else if (request.Mobile.IsFalsy())
            {
                getUserRequest.Mobile = request.Mobile;
            }

            var postRequest = new MallCardPostRequestV2()
            {
                UserInfo = request.mcSetting,
                MallCardPostCModel = new MallCardPostCModel()
                {
                    ID = request.MallCardID,
                    MallID = request.MallID,
                    Mobile = request.Mobile,
                    OauthID = request.OauthID,
                    MiniOpenID = request.MiniOpenID,
                    UnionID = request.UnionID,
                    Access_Token = request.Access_Token,
                    SNSType = request.SNSType,
                    Pwd = request.Pwd,
                    RefID = request.RefID,
                    DataSource = request.DataSource,
                    UID = request.UID,
                    IsChangeCard = request.IsChangeCard,
                    InvitedUID = request.InvitedUID,
                    IP = ip,
                    BusinessSourceID = request.BusinessSourceID,
                    BusinessSourceData = request.BusinessSourceData
                }
            };

            var resUser = await Service.Client.APIClient.GetInstance.PostMallCardAsync(postRequest);
            if (resUser.IsNotSuccess())
            {
                return result.With(resUser);
            }

            result.Data.Token = resUser.Data.Token;
            result.Data.ProjectType = resUser.Data.ProjectType;
            result.Data.UID = resUser.Data.UID;
            result.Data.MallID = resUser.Data.MallID;
            return result.WithOK();
        }

        #endregion

        #region {查询开卡状态}
        /// <summary>
        /// 查询用户开卡状态
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<EnvelopeResult<WxMemberOpenCardStatusData>> GetOpenCardStatusAsync(WxMemberOpenCardStatusRequest request,long uid)
        {
            var result = EnvelopeResult<WxMemberOpenCardStatusData>.Empty();
            var statusResult = GetMallCardStatusResponseV2(request,uid);
            if (statusResult.IsNotSuccess())
            {
                return result.With(statusResult);
            }

            result.Data.IsMember = statusResult.Data.IsMember;
            result.Data.IsISVMemberNormal = statusResult.Data.IsISVMemberNormal;
            result.Data.OnceExistISVMember = statusResult.Data.OnceExistISVMember;

            if (!statusResult.Data.IsISVMemberNormal)
            {
                var asyncRequest = new GetAsyncOpenCardRequest()
                {
                    Header = request.Header,
                    MallID = request.MallID,
                    UserID = uid
                };
                var asyncResult = await Service.Client.APIClient.GetInstance.GetAsyncOpenCardAsync(asyncRequest);
                if (asyncResult.IsNotSuccess())
                {
                    return result.With(asyncResult);
                }
                if (asyncResult.IsSuccess() && asyncResult.Data?.SyncState == SyncState.Success)
                {
                    statusResult = GetMallCardStatusResponseV2(request, uid);
                    if (statusResult.IsSuccess())
                    {
                        result.Data.IsMember = statusResult.Data.IsMember;
                        result.Data.IsISVMemberNormal = statusResult.Data.IsISVMemberNormal;
                        result.Data.OnceExistISVMember = statusResult.Data.OnceExistISVMember;
                    }
                }

                result.Data.SyncState = asyncResult.Data?.SyncState ?? SyncState.NotExis;
            }

            return result.WithOK();
        }

        /// <summary>
        /// 获取会员卡状态
        /// </summary>
        /// <param name="request"></param>
        /// <param name="authToken"></param>
        /// <returns></returns>
        private static GetMallCardStatusResponseV2 GetMallCardStatusResponseV2(WxMemberOpenCardStatusRequest request, long uid, string authToken = "")
        {
            var req = new GetMallCardStatusRequest()
            {
                Header = request.Header,
                MallID = request.MallID,
                OauthID = request.OpenID,
                SNSType = SNSType.WeiXin,
                UserID = uid
            };

            return Service.Client.APIClient.GetInstance.GetMallCardStatusV2(req);
        }
        #endregion
    }
}