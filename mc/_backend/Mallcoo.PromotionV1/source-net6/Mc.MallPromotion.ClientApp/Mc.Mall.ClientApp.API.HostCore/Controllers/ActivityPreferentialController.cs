using Mc.Discount.Service.ContractModel;
using Mc.Mall.ClientApp.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Mall.ClientApp.API.HostCore.Controllers
{
    /// <summary>
    /// 活动优惠核心接口
    /// </summary>
    [Route("[controller]/[action]")]
    [ApiController]
    public class ActivityPreferentialController : BaseApiController
    {
        #region 业务
        private readonly ActivityPreferentialService preferentialService;
        public ActivityPreferentialController(ActivityPreferentialService preferentialService)
        {
            this.preferentialService = preferentialService;
        }
        #endregion


        #region 查询券权益信息
        /// <summary>
        /// 查询券权益信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetStandardRightsResponse> GetDiscounts(GetStandardRightsRequest request)
        {
            return await preferentialService.GetDiscounts(request);
        }
        #endregion

        #region 使用
        [HttpPost]
        public async Task<DeductStandardRightsResponse> UseDiscounts(DeductStandardRightsRequest request)
        {
            return await preferentialService.UseDiscounts(request);
        }
        #endregion

        #region 回滚
        [HttpPost]
        public async Task<RollbackStandardRightsResponse> RollbackDiscounts(RollbackStandardRightsRequest request)
        {
            return await preferentialService.RollbackDiscounts(request);
        }
        #endregion
    }
}
