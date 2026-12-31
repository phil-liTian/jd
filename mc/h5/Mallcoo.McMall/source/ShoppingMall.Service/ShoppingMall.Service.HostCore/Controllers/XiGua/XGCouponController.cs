using ShoppingMall.Service.XiGua;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ShoppingMall.Service.HostCore.Controllers.XiGua
{
    /// <summary>
    /// 西瓜券
    /// </summary>
    [RoutePrefix("XiGua")]
    public class XGCouponController : BaseApiController
    {
        /// <summary>
        /// 西瓜券核销通知
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("Verify/Notify")]
        public XGResponse VerifyNotify(XGVerifyNotifyRequest request)
        {
            return XGCouponService.GetInstance.VerifyNotify(request);
        }

        /// <summary>
        /// 西瓜券投放通知
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("PutIn/Notify")]

        public XGResponse PutInNotify(XGPutInNotifyRequest request)
        {
            return XGCouponService.GetInstance.PutInNotify(request);
        }
    }

}
