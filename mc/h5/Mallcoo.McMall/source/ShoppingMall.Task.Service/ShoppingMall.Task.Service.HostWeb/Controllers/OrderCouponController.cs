using Mc.HF.ContractModels;
using ShoppingMall.Task.OrderService.OrderCoupon;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ShoppingMall.Task.Service.HostWeb.Controllers
{
    /// <summary>
    /// 券订单相关
    /// </summary>
    [RoutePrefix("OrderCoupon")]
    public class OrderCouponController : BaseController
    {

        [HttpPost]
        [Route("CouponUseCancel/Subscribe")]
        public JobResponse CouponUseCancelSubscribe() {
            var result = new JobResponse();
            try
            {
                CouponUseCancelService.GetInstance.CouponUseCancel();
            }
            catch (Exception ex)
            {
                result.Code = -1;
                result.Message = ex.Message;
            }
            return result;
        }
    }
}
