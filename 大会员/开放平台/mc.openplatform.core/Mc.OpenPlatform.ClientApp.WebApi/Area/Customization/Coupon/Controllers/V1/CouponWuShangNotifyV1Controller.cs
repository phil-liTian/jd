using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Customization.CouponWuShang;
using Mc.OpenPlatform.ClientApp.Service.Customization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;
using APIResponse = Mc.OpenPlatform.ClientApp.ContractModel.APIResponse;

namespace Mc.OpenPlatform.ClientApp.WebApi.Area.Customization.Coupon.Controllers.V1
{
    /// <summary>
    /// 武商券通知接口
    /// </summary> 
    [Route("CouponWuShang/Notify/v1")]
    public class CouponWuShangNotifyV1Controller : BaseController
    {
        #region 接收武商券核销通知
        /// <summary>
        /// 接收武商券核销通知 每天1100
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("Use")]
        public async Task<APIResponse> Use([FromBody] ReceiveUseNotifyParam request)
        {
            return await CouponWuShangNotifyService.GetInstance.Use(request);
        }
        #endregion
    }
}
