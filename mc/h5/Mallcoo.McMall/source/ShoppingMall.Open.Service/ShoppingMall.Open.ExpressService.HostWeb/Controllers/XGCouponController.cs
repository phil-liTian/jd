using ShoppingMall.Open.Business.Model.XiGuaCoupon;
using ShoppingMall.Open.Business.XGCoupon;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ShoppingMall.Open.ExpressService.HostWeb.Controllers
{
    /// <summary>
    /// 西瓜券
    /// </summary>
    [RoutePrefix("XiGua")]
    public class XGCouponController : ApiController
    {


        /// <summary>
        /// 西瓜券核销通知(废弃)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        //[HttpPost]
        //[HttpGet]
        //[Route("Verify/Notify")]
        //public XGResponse VerifyNotify(XGVerifyNotifyRequest request)
        //{
        //    return XGCouponBusiness.GetInstance.VerifyNotify(request);
        //}


        /// <summary>
        /// 西瓜券投放通知(废弃)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        //[HttpPost]
        //[HttpGet]
        //[Route("PutIn/Notify")]
        //public XGResponse PutInNotify(XGPutInNotifyRequest request) {
        //    return XGCouponBusiness.GetInstance.PutInNotify(request);
        //}
    }
}
