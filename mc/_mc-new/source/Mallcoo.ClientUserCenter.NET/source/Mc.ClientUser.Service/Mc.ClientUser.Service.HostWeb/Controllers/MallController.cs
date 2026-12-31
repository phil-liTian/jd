using Mc.ClientUser.Service.ContractModel;
using Microsoft.AspNetCore.Mvc;

namespace Mc.ClientUser.Service.HostWeb.Controllers
{
    public class MallController : BaseApiController
    {
        /// <summary>
        /// Get商场
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<MallGetResponse> GetMall(MallGetRequest request)
        {
            return await MallService.GetMall(request);
        }

        /// <summary>
        /// 获取升降级规则列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GradeChangeRuleCModelResponse> GetGradeChangeRuleList(GradeChangeRuleCModelRequest request)
        {
            return await MallService.GetGradeChangeRuleList(request);
        }
        /// <summary>
        /// 商场熔断
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> BlowMall(BlowMallRequest request)
        {
            return await MallService.BlowMall(request);
        }
        /// <summary>
        /// 取消Mall锁定
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> CancleBlowMall(BlowMallRequest request)
        {
            return await MallService.CancleBlowMall(request);

        }

    }
}
