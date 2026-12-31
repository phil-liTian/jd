using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using OuterApi.Common;
using OuterApi.Controllers.Interface;
using OuterApi.Exceptions;
using OuterApi.Models.EnergyMonster;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;

namespace OuterApi.Controllers
{
    [RoutePrefix("energymonster")]
    public class EnergyMonsterController : ApiController
    {
        const string McExconfig_McOpenPlatformApp = "EnergyMonster_McOpen10App";
        public class App
        {
            public string AppId { get; set; }
            public string Secret { get; set; }
            public string AESKey { get; set; }
            public string AESIV { get; set; }
        }
        private App GetApp(string appId)
        {
            #region 测试环境
            //测试环境
            if (Util.Config.EnvironmentType == "0")
            {
                switch (appId)
                {
                    case "testsm7iqfhkx4580tgo":
                        return new App()
                        {
                            AppId = "testsm7iqfhkx4580tgo",
                            AESIV = "W5d0JGCcHOZkyuQA",
                            AESKey = "k8n72i1csbxrt5uh4ozy3af0e6lj9mpd",
                            Secret = "q2nfMS1Q4Icadr9WUw5xAkDJKZoRhjgP",
                        };
                }
            }
            #endregion
            switch (appId)
            {
                case "nq96z3xvgyakwt78":
                    return new App()
                    {
                        AppId = "nq96z3xvgyakwt78",
                        AESIV = "DjN98xTPzgdWnyC5",
                        AESKey = "hoqzlr0539edxg48byip2ckt6u7mnawf",
                        Secret = "WhSHkxfD6i9PMzZFKt7vTAcrG8wJ1unL",
                    };
            }
            return null;
        }

        public BaseResponse ParamError()
        {
            BaseResponse result = new BaseResponse();
            result.Code = (int)ResponseCode.ParamError;
            result.Message = ResponseCode.ParamError.Description();
            return result;
        }

        public BaseResponse SignAuthError()
        {
            BaseResponse result = new BaseResponse();
            result.Code = (int)ResponseCode.SignError;
            result.Message = ResponseCode.SignError.Description();
            return result;
        }

        public BaseResponse OtherError(string msg = null)
        {
            BaseResponse result = new BaseResponse();
            result.Code = (int)ResponseCode.Fail;
            if (string.IsNullOrWhiteSpace(msg))
            {
                result.Message = ResponseCode.Fail.Description();
            }
            else
            {
                result.Message = msg;
            }
            return result;
        }

        /// <summary>
        /// 对外接口
        /// </summary>
        /// <param name="body"></param>
        /// <returns></returns>
        [Route("api/{mallcooMallId}")]
        public async Task<BaseResponse> API(long mallcooMallId, BasicRequest request)
        {
            //获取app
            var app = GetApp(request.AppId);
            if (app == null)
            {
                return OtherError();
            }
            object response;
            try
            {
                //解密
                var requestJsonString = Util.EncryptHelper.AES_CBC_Decrypt(request.Data, app.AESIV, app.AESKey);
                if (string.IsNullOrWhiteSpace(requestJsonString))
                {
                    return OtherError();
                }
                var baseRequest = JsonConvert.DeserializeObject<BaseRequest>(requestJsonString);
                //处理业务

                switch (baseRequest.Method)
                {
                    case "GetUserAdvancedInfoByMobile":
                        response = await GetUserAdvancedInfoByMobile(mallcooMallId, requestJsonString, app);
                        break;
                    case "OpenUserMallcardByMobile":
                        response = await OpenUserMallcardByMobile(mallcooMallId, requestJsonString, app);
                        break;
                    case "UserScorePlusByMobile":
                        response = await UserScorePlusByMobile(mallcooMallId, requestJsonString, app);
                        break;
                    case "UserScoreSubtractByMobile":
                        response = await UserScoreSubtractByMobile(mallcooMallId, requestJsonString, app);
                        break;
                    default:
                        response = null;
                        break;
                }
            }
            catch (SignAuthException)
            {
                return SignAuthError();
            }
            catch (ParamErrorException)
            {
                return ParamError();
            }
            catch (NotConfiguredException ex)
            {
                return OtherError(ex.Message);
            }
            catch (Exception ex)
            {
                return OtherError(ex.Message);
            }
            //加密返回
            if (response == null)
            {
                return OtherError();
            }
            else
            {
                var responseJson = JsonConvert.SerializeObject(response);
                var responseEncryptJson = Util.EncryptHelper.AES_CBC_Encrypt(responseJson, app.AESIV, app.AESKey);
                return new BaseResponse()
                {
                    Code = (int)ResponseCode.Success,
                    Data = responseEncryptJson,
                };
            }
        }

        /// <summary>
        /// 根据手机号获取会员信息接口
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="jsonString"></param>
        /// <param name="app"></param>
        /// <returns></returns>
        private async Task<object> GetUserAdvancedInfoByMobile(long mallId, string jsonString, App app)
        {
            var request = JsonConvert.DeserializeObject<GetUserByMobileRequest>(jsonString);
            //签名及参数验证
            CheckSignAndParamValid(request, app);
            //调用开放平台接口
            var openRes = await McOpenAPI<Models.OpenAPI.V1.User.GetUserAdvancedInfoByMobileParam, object>(mallId, new Models.OpenAPI.V1.User.GetUserAdvancedInfoByMobileParam()
            {
                Mobile = request.Mobile,
            }, async (param, mcOpenApp) =>
            {
                var _res = await Util.McOpenAPI.GetInstance.GetUserAdvancedInfoByMobileV1(param, mcOpenApp);
                return _res;
            });
            return openRes;
        }

        /// <summary>
        /// 手机号直接注册新用户接口
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="jsonString"></param>
        /// <param name="app"></param>
        /// <returns></returns>
        private async Task<object> OpenUserMallcardByMobile(long mallId, string jsonString, App app)
        {
            var request = JsonConvert.DeserializeObject<OpenUserMallcardByMobileRequest>(jsonString);
            //签名及参数验证
            CheckSignAndParamValid(request, app);
            //调用开放平台接口
            var openRes = await McOpenAPI<Models.OpenAPI.V1.User.OpenByMobile, object>(mallId, new Models.OpenAPI.V1.User.OpenByMobile()
            {
                Mobile = request.Mobile,
                DataSource = request.DataSource,
            }, async (param, mcOpenApp) =>
            {
                var _res = await Util.McOpenAPI.GetInstance.OpenUserMallCardByByMobile(param, mcOpenApp);
                return _res;
            });
            return openRes;
        }

        /// <summary>
        /// 根据手机号增加会员积分
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="jsonString"></param>
        /// <param name="app"></param>
        /// <returns></returns>
        private async Task<object> UserScorePlusByMobile(long mallId, string jsonString, App app)
        {
            var request = JsonConvert.DeserializeObject<UserScorePlusByMobileRequest>(jsonString);
            //签名及参数验证
            CheckSignAndParamValid(request, app);
            //调用开放平台接口
            var openRes = await McOpenAPI<Models.OpenAPI.V1.User.PlusBonusByMobile, object>(mallId, new Models.OpenAPI.V1.User.PlusBonusByMobile()
            {
                Mobile = request.Mobile,
                Score = request.Score,
                TransID = request.TransID,
                ScoreEvent = request.ScoreEvent,
                Reason = request.Reason,
            }, async (param, mcOpenApp) =>
            {
                var _res = await Util.McOpenAPI.GetInstance.UserScorePlusByMobile(param, mcOpenApp);
                return _res;
            });
            return openRes;
        }

        /// <summary>
        /// 根据手机号扣减会员积分
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="jsonString"></param>
        /// <param name="app"></param>
        /// <returns></returns>
        private async Task<object> UserScoreSubtractByMobile(long mallId, string jsonString, App app)
        {
            var request = JsonConvert.DeserializeObject<UserScoreSubtractByMobileRequest>(jsonString);
            //签名及参数验证
            CheckSignAndParamValid(request, app);
            //调用开放平台接口
            var openRes = await McOpenAPI<Models.OpenAPI.V1.User.SubtractBonusByMobile, object>(mallId, new Models.OpenAPI.V1.User.SubtractBonusByMobile()
            {
                Mobile = request.Mobile,
                Score = request.Score,
                TransID = request.TransID,
                ScoreEvent = request.ScoreEvent,
                Reason = request.Reason,
            }, async (param, mcOpenApp) =>
            {
                var _res = await Util.McOpenAPI.GetInstance.UserScoreSubtractByByMobile(param, mcOpenApp);
                return _res;
            });
            return openRes;
        }

        /// <summary>
        /// 签名及参数验证
        /// </summary>
        /// <typeparam name="TRequest"></typeparam>
        /// <param name="request"></param>
        /// <param name="app"></param>
        /// <exception cref="SignAuthException"></exception>
        /// <exception cref="ParamErrorException"></exception>
        private void CheckSignAndParamValid<TRequest>(TRequest request, App app) where TRequest : BaseRequest
        {
            //签名验证
            if (!request.CheckSign(app.Secret))
            {
                throw new SignAuthException();
            }
            //参数验证
            if (!request.ParamValid())
            {
                throw new ParamErrorException();
            }
        }


        private async Task<TResponse> McOpenAPI<TRequest, TResponse>(long mallId, TRequest request, Func<TRequest, Models.OpenAPI.OpenAPIAppConfig, Task<TResponse>> func)
        {
            var mcOpenApp = await Util.MallExconfigHelper.GetMcOpenPlatformApp(mallId, McExconfig_McOpenPlatformApp);
            if (mcOpenApp == null)
            {
                throw new NotConfiguredException();
            }
            return await func(request, mcOpenApp);
        }

#if DEBUG
        [Route("AESEncrypt/{mallcooMallId}")]

        public async Task<string> AESEncrypt(long mallcooMallId, BasicRequest request)
        {
            var app = GetApp(request.AppId);
            return Util.EncryptHelper.AES_CBC_Encrypt(request.Data, app.AESIV, app.AESKey);
        }

        [Route("AESDecrypt/{mallcooMallId}")]

        public async Task<string> AESDecrypt(long mallcooMallId, BasicRequest request)
        {
            var app = GetApp(request.AppId);
            return Util.EncryptHelper.AES_CBC_Decrypt(request.Data, app.AESIV, app.AESKey);
        }
#endif
    }
}