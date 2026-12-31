using Mc.Mall.ClientApp.Service;
using Mc.Mall.Code;
using Mc.Park.DiscountService.ContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Mall.ClientApp.API.HostCore.Controllers
{
    /// <summary>
    /// 活动优惠核心接口
    /// </summary>
    public class ActivityPreferentialController : BaseApiController
    {
        #region 业务
        private static ActivityPreferentialService preferentialService = new ActivityPreferentialService();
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
