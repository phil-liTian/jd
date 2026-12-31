using Mallcoo.LiteApp.API.Client;
using Mallcoo.LiteApp.Business.UserRiskControlClient;
using Mallcoo.LiteApp.Business.UserRiskControlClient.Request;
using Mallcoo.LiteApp.ClientApp.WebSite.Models;
using Mallcoo.LiteApp.ClientApp.WebSite.Models.jd;
using Mc.ClientUser.Service.ContractModel;
using Mc.Mall.Code;
using Mc.Mall.Enum;
using Mc.Mall.Service.ContractModel;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Mallcoo.LiteApp.ClientApp.WebSite.Area.API
{
    [Route("api/jd/identitys")]
    [Mallcoo.LiteApp.ClientApp.WebSite.Filters.ExceptionFilterAttibute]
    public class JdIdentitysController : ApiControllerBase
    {

        private int userNotFoundCode = 328; // 用户不存在的Code（登录接口返回的Code）
        [HttpPost]
        [Route("Login")]
        public async Task<JdUserRegisterAndLoginResponse> Login(JdUserRegisterAndLoginRequest request)
        {
            if (string.IsNullOrEmpty(request.AuthCode)) {
                return new JdUserRegisterAndLoginResponse()
                {
                    Code = CodeEnum.ParamsError.GetValue(),
                    Message = CodeEnum.ParamsError.GetDesc()
                };
            }
            #region 用户拦截-初始化参数
            InterceptRequest interceptRequest = new InterceptRequest()
            {
                mallId = request.MallID,
                snsType = request.SNSType.GetValue(),
                mobile = request.Mobile,
            };
            #endregion
            JdUserRegisterAndLoginResponse result = new JdUserRegisterAndLoginResponse();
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
            
           // if (!string.IsNullOrEmpty(request.AuthCode)) { //获取手机号
                var JdMiniMobileRes=await LiteAppServiceClient.GetInstance.GetJdMiniMobile(new Service.ContractModel.DTO.User.Params.JdMiniIdentityRequest()
                {
                    MallId=request.MallID,
                    AppId=request.AppID,
                    AuthCode=request.AuthCode
                });
                if (JdMiniMobileRes.Code !=LiteApp.Code.ApiReponseCode.Success || JdMiniMobileRes.Data == null) 
                {
                    result.Code = -1;
                    result.Message = JdMiniMobileRes.Message;
                    return result;
                }
                request.Mobile = JdMiniMobileRes.Data.Mobile;
                #region 用户拦截-变更参数
                interceptRequest.mobile = request.Mobile;
                interceptRequest.useComponent = true;
                #endregion
            //}
            //else if (!string.IsNullOrWhiteSpace(request.Keyword) && !string.IsNullOrWhiteSpace(request.GraphicVCode))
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

            //#region 验证短信验证码
            ////验证短信验证码
            //else  if (!string.IsNullOrWhiteSpace(request.VCode))
            //{
            //    VerSMSCodeRequest reqSMSCode = new VerSMSCodeRequest()
            //    {
            //        MallID = request.MallID,
            //        Mobile = request.Mobile,
            //        SMSType = request.SMSType,
            //        VCode = request.VCode
            //    };
            //    var resCC = await _CheckCode(reqSMSCode);
            //    if (resCC.Code != CodeEnum.Success.GetValue())
            //    {
            //        result.Code = resCC.Code;
            //        result.Message = resCC.Message;
            //        return result;
            //    }
            //}
            //#endregion

            var resLogin = await LoginForThird(request.MallID, request.Mobile);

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
                if (request.Mobile.Equals(result.Data?.Mobile ?? ""))
                {
                    #region 用户拦截-认证登录
                    interceptRequest.mobile = result.Data.Mobile;
                    interceptRequest.interceptPoint = 2;
                    UserRiskControlClient.UserRiskControl(interceptRequest);
                    #endregion
                }
                if (result.Data!=null) {
                    result.Data.OpenId = JdMiniMobileRes.Data.OpenId;
                    result.Data.XId = JdMiniMobileRes.Data.XId;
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
                    DataSource = DataSource.Web,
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
            var resLogin2 = await LoginForThird(request.MallID, request.Mobile);
            if (resLogin2 != null && (resLogin2.Code != userNotFoundCode))
            {
                result = resLogin2;
                if (result.Data != null)
                {
                    result.Data.OpenId = JdMiniMobileRes.Data.OpenId;
                    result.Data.XId = JdMiniMobileRes.Data.XId;
                    result.Data.IsRegister = true;
                }
                #region 用户拦截-认证登录
                interceptRequest.interceptPoint = 2;
                UserRiskControlClient.UserRiskControl(interceptRequest);
                #endregion
                return result;
            }
            return result;
        }

        public async Task<JdUserRegisterAndLoginResponse> LoginForThird(long mallId,string mobile) {
            Mc.ClientUser.Service.ContractModel.LoginForThirdRequest reqThird = new Mc.ClientUser.Service.ContractModel.LoginForThirdRequest()
            {
                MallID = mallId,
                Mobile = mobile
            };
            UserLoginCModelResponse result = await Mc.ClientUser.Service.Client.APIClient.GetInstance.LoginForThirdAsync(reqThird);
            return new JdUserRegisterAndLoginResponse()
            {
                Code = result.Code,
                Message = result.Message,
                Data = result.Data == null ? null : new JdUserRegisterAndLoginModel()
                {
                    MallID = result.Data.MallID,
                    UID = result.Data.UID,
                    Token= result.Data.Token,
                    ProjectType= result.Data.ProjectType,
                    Mobile = result.Data.Mobile,
                }
            };
        }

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
    }
}
