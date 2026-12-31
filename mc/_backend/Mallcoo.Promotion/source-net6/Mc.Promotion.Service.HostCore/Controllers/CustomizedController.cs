using Mc.Promotion.Service.ContractModel;
using Mc.Promotion.Service.HostCore.Core;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Promotion.Service.HostCore.Controllers
{
    /// <summary>
    /// 定制
    /// </summary>
    [Route("[controller]/[action]")]
    public class CustomizedController : BaseController
    {
        #region service
        /// <summary>
        /// 定制业务
        /// </summary>
        private readonly CustomizedService customizedService;
        public CustomizedController(CustomizedService customizedService)
        {
            this.customizedService = customizedService;
        }
        #endregion

        #region 查询活动列表
        /// <summary>
        /// 获取活动列表【下拉选择使用】
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetDropDownActivityListResponse> GetChoiceActivityList(GetDropDownActivityListRequest request)
        {
            return await customizedService.GetChoiceActivityList(request);
        }
        #endregion


        #region 查询活动详细
        /// <summary>
        /// 查询活动详细
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetHYActivityByIDResponse> GetActByID(GetHYActivityByIDRequest request)
        {
            return await customizedService.GetActByID(request: request, huiForeEndUrl: WebConfig.Hui_Fore_End);
        }
        #endregion
    }
}
