using Mc.Content.ClientApp.Service;
using Mc.Content.ClientApp.Service.ContractModel;
using Mc.Content.ClientApp.WebApi.Util;
using Mc.Mall.Code;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Content.ClientApp.WebApi.Controllers
{
    /// <summary>
    /// 推荐位
    /// </summary>
    public class RecommendController : BaseApiController
    {
        /// <summary>
        /// 获取当前模块上可以使用的推荐位信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<RecommendResponse> GetRecommend(RecommendRequest request)
        {
            RecommendResponse response = new RecommendResponse();
            if (request == null)
            {
                response.Code = CodeEnum.ParamsError.GetValue();
                response.Message = CodeEnum.ParamsError.GetDesc();
                return response;
            }
            response.Data = await RecommendService.GetInstance.GetUsable(request,baseUrl: Util.Config.Customv3_Service);
            return response;
        }

        /// <summary>
        /// 获取评论列表，参数加密
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<RecommendResponse> GetRecommendEn(EncryptRequest request)
        {
            RecommendRequest recommendRequest = DecryptionHelper.DecryptAndParse<RecommendRequest>(request);
            RecommendResponse response = new RecommendResponse();
            if (recommendRequest == null)
            {
                response.Code = CodeEnum.ParamsError.GetValue();
                response.Message = CodeEnum.ParamsError.GetDesc();
                return response;
            }
            response.Data = await RecommendService.GetInstance.GetUsable(recommendRequest, baseUrl: Util.Config.Customv3_Service);
            return response;
        }
    }
}
