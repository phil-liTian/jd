using Mallcoo.ClientUser.WebApi.TDIdentify;
using Mc.ClientUser.API.Business.Model.SlideCaptcha;
using Mc.ClientUser.API.Business.Proxy;
using Mc.ClientUser.Util;
using Mc.Common.Service.ContractModel;
using Mc.Mall.Code;
using Microsoft.AspNetCore.Mvc;
using APIModel = Mc.ClientUser.API.ContractModel;

namespace Mc.ClientUser.API.HostCore.Controllers
{
    /// <summary>
    /// 图形验证码
    /// </summary>
    public class GraphicVcodeController : BaseApiController
    {
        /// <summary>
        /// 获取图形验证码
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<APIModel.GetGraphicVcodeResponse> Get(GetVCodeRequest request)
        {
            APIModel.GetGraphicVcodeResponse result = new APIModel.GetGraphicVcodeResponse();
            GetVCodeResponse resVC = await Mc.Common.Service.Client.CommonServiceClient.GetInstance.GetVCodeAsync(request);
            if (resVC.Code != CodeEnum.Success.GetValue())
            {
                result.Code = resVC.Code;
                result.Message = resVC.Message;
                return result;
            }
            result.Data = ModelConverter.ConvertObject<GetVCodeModel, APIModel.GraphicVcodeCModel>(resVC.Data);
            return result;
        }

        /// <summary>
        /// Web端 验证图形验证码
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<APIModel.ResponseModel> CheckWeb(CheckVCodeRequest request)
        {
            APIModel.ResponseModel result = new APIModel.ResponseModel();
            ResponseModel resVC = await Mc.Common.Service.Client.CommonServiceClient.GetInstance.CheckVCodeCSAsync(request);
            result.Code = resVC.Code;
            result.Message = resVC.Message;
            return result;
        }

        /// <summary>
        /// 获取滑块验证码会话ID
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<APIModel.GetSlideSessionIdCResponse> GetSlideSessionId(APIModel.GetSlideSessionIdCRequest request)
        {
            APIModel.GetSlideSessionIdCResponse result = new APIModel.GetSlideSessionIdCResponse();

            // Convert APIModel to Request
            var slideRequest = new GetSlideSessionIdRequest
            {
                Ip = request.IP,
                UserAgent = request.UserAgent,
                ClientType = request.ClientType,
                ClientVersion = request.ClientVersion,
                Uuid = request.Uuid,
                FingerPrint = request.FingerPrint
            };

            slideRequest.Ip = GetIPUtil.GetUserIPByDefault(slideRequest.Ip);

            GetSlideSessionIdResponse res = await SlideCaptchaClient.GetInstance.GetSlideSessionIdAsync(slideRequest);
            if (res.Code != 1)
            {
                result.Code = res.Code;
                result.Message = res.Message;
                return result;
            }

            // Convert Response to APIModel
            result.Data = new APIModel.SlideCaptchaCModel
            {
                AppId=res.Data.AppId,
                SceneId=res.Data.SceneId,
                SessionId = res.Data.SessionId,
                Code = res.Data.Code
            };

            return result;
        }

        /// <summary>
        /// 获取验证码版本
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<APIModel.GetCaptchaVersionCResponse> GetCaptchaVersion(APIModel.GetCaptchaVersionCRequest request)
        {
            APIModel.GetCaptchaVersionCResponse result = new APIModel.GetCaptchaVersionCResponse();

            var slideRequest = new GetCaptchaVersionRequest
            {
                Scene = request.Scene
            };

            GetCaptchaVersionResponse res = await SlideCaptchaClient.GetInstance.GetCaptchaVersionAsync(slideRequest);
            if (res.Code != 1)
            {
                result.Code = res.Code;
                result.Message = res.Message;
                return result;
            }

            result.Data = res.Data;

            return result;
        }
    }
}
