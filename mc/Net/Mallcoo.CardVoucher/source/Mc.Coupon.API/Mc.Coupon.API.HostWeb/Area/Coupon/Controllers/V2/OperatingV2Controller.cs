using Mc.Coupon.API.ContractModel;
using Mc.Coupon.API.ContractModel.DTO.V2.OperatingCoupon;
using Mc.Coupon.API.Service;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Coupon.API.HostCore.Area.Coupon.Controllers.V2
{
    /// <summary>
    /// 券操作相关接口 V2
    /// </summary>
    [Route("Coupon/Operating/v2")]
    public class OperatingV2Controller : BaseController
    {
        #region 券冻结与解冻(恢复正常)
        /// <summary>
        /// 券冻结与解冻(恢复正常)【支持部分成功 或 全部成功】
        /// </summary>
        /// <param name="param"></param>
        /// <returns>可能会返回的Code有：1、2、3、6、649、677</returns>
        [HttpPost]
        [Route("FreezeAndThaw/")]
        public Task<APIResponse<FreezeAndThawV2Model>> FreezeAndThaw(FreezeAndThawV2Param param)
        {
            return FreezeAndThawService.GetInstance.FreezeAndThaw(param);
        }
        #endregion
    }
}
