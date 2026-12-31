using Mc.CardVoucher.TS.Service.MpSend;
using Mc.HF.ContractModels;
using Microsoft.AspNetCore.Mvc;

namespace Mc.CardVoucher.TS.HostWeb.Controllers
{
    /// <summary>
    /// 后台发券 Controller
    /// </summary>
    [Route("MPSend/v1")]
    public class MPSendController : BaseApiController
    {
        #region 后台发券调用卡券接口进行发券
        /// <summary>
        /// 后台发券调用卡券接口进行发券
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("SendCoupon")]
        public async Task<JobResponse<string>> SendCoupon(JobRequestString request)
        {
            return await MPSendCouponService.GetInstance.SendCoupon(request);
        }
        #endregion
    }
}