using Microsoft.AspNetCore.Mvc;
using Mc.ClientUser.Service.ContractModel;

namespace Mc.ClientUser.Service.HostWeb.Controllers
{
    public class DouYinController : BaseApiController
    {
        /// <summary>
        /// 抖音小程序登录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<LoginDouYinMiniResponse> LoginDouYinMini(LoginDouYinMiniRequest request)
        {
            return await DouYinService.LoginDouYinMini(request);
        }
        
        /// <summary>
        /// 抖音无感积分可积分判定
        /// </summary>
        /// <param name="request">一笔核销消费的判定入参，字段口径对齐自动积分交易事件通知</param>
        /// <returns>判定结果，Code=1 表示判定完成，是否可积分与具体原因见 Data</returns>
        [HttpPost]
        public async Task<ResponseModel<DouyinPointsEligibilityModel>> CheckPointsEligible([FromBody] DouyinPointsEligibilityRequest request)
        {
            return await DouyinPointsEligibilityService.CheckEligibilityAsync(request);
        }

        /// <summary>
        /// 按商场/集团校验抖音会员卡配置是否存在，并解析商户 ID
        /// </summary>
        /// <param name="request">MallPoiCode、ShopPoiCode；AccountId 已废弃可忽略</param>
        /// <returns>校验结果；Code=1 通过，其余为具体失败原因；MallId/ShopId 按可解析情况回填</returns>
        [HttpPost]
        public async Task<ResponseModel<DouyinMallCheckModel>> CheckMallAccount([FromBody] DouyinMallCheckRequest request)
        {
            return await DouyinMallCheckService.CheckAsync(request);
        }
    }
}
