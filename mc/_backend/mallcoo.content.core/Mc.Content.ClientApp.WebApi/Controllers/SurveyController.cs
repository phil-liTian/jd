using Mc.ClientUser.Service.ContractModel;
using Mc.Content.ClientApp.WebApi.Util;
using Mc.Content.ClientApp.Service;
using Mc.Content.ClientApp.Service.ContractModel;
using Mc.Mall.Code;
using Newtonsoft.Json.Linq;
using Microsoft.AspNetCore.Mvc;
using Mc.Mobile.API.Util.Filters;

namespace Mc.Content.ClientApp.WebApi.Controllers
{
    public class SurveyController : BaseApiController
    {
        private static SurveyService surveyService = new SurveyService();
        private static readonly RedisCacheBase RedisCacheBase = new RedisCacheBase();
        /// <summary>
        /// 
        /// </summary>
        /// <param name="wid">问卷ID</param>
        /// <param name="url">完成问卷重定向地址</param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<Mc.Content.ClientApp.Service.ContractModel.ResponseModel<string>> GoToSurvey(SurveyUrlRequest req)
        {
            var result = new Mc.Content.ClientApp.Service.ContractModel.ResponseModel<string>();
            if (string.IsNullOrWhiteSpace(req.wid))
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            var _url = await Task.Factory.StartNew(() => surveyService.GetSurveyUrl(UID.ToString(), req.wid, req.url));
            result.Data = _url;
            return result;
        }

        [HttpPost]
        [CheckUserToken]
        public async Task<Mc.Content.ClientApp.Service.ContractModel.ResponseModel<bool>> IsAnswered(IsAnsweredRequest req)
        {
            var result = new Mc.Content.ClientApp.Service.ContractModel.ResponseModel<bool>();
            if (string.IsNullOrWhiteSpace(req.wid))
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            var isAnswered = await surveyService.IsAnswered(UID, req.wid, req.mallid, req.ds);
            result.Data = isAnswered;
            return result;
        }

        [HttpPost]
        [CheckUserToken]
        public async Task<Mc.Content.ClientApp.Service.ContractModel.ResponseModel<GetAwardResponse>> GetAward(GetAwardRequest req)
        {
            var result = new Mc.Content.ClientApp.Service.ContractModel.ResponseModel<GetAwardResponse>();
            //处理过程偏慢，防止用户一直刷新页面造成数据错误
            var key = string.Format("surveyAward:{0}:{1}", req.wid, UID);
            var isProcessing = RedisCacheBase.Get<string>(key) == "1";
            if (isProcessing)
            {
                result.Code = 0;
                result.Message = "处理中，请稍后刷新";
                return result;
            }
            RedisCacheBase.Set<string>(key, "1", TimeSpan.FromSeconds(10));

            if (string.IsNullOrWhiteSpace(req.wid))
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            result = await surveyService.GetAward(UID, req.wid, req.mallid, req.ds);
            RedisCacheBase.Remove(key);
            return result;
        }
    }
}
