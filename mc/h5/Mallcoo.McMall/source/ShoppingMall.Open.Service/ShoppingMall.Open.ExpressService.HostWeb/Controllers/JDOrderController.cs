using ShoppingMall.ContractModel;
using ShoppingMall.Open.Business;
using ShoppingMall.Open.Business.Model.JD;
using ShoppingMall.Open.ExpressService.HostWeb.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
//using System.Web.Mvc;
using System.Web.Http;

namespace ShoppingMall.Open.ExpressService.HostWeb.Controllers
{
    /// <summary>
    /// 京东商品回调
    /// </summary>
    [ActionParamParseFilter]
    [ApiExceptionFilter]
    public class JDOrderController : ApiController
    {
        /// <summary>
        /// 京东商品sku更新通知
        /// </summary>
        [HttpPost]
        [Route("api/JDOrder/UpdateSku")]
        public JDCallBackResponse UpdateSku(UpdateSkuRequest request)
        {
            return JDCallBackBusiness.GetInstance.UpdateSku(request);
        }

        /// <summary>
        /// 京东订单状态全程跟踪通知
        /// </summary>
        [HttpPost]
        [Route("api/JDOrder/OrderFullTrace")]
        public JDCallBackResponse OrderFullTrace(OrderFullTraceRequest request)
        {
            return JDCallBackBusiness.GetInstance.OrderFullTrace(request);
        }

        /// <summary>
        /// 京东退单状态全程跟踪通知
        /// </summary>
        [HttpPost]
        [Route("api/JDOrder/RefundFullTrace")]
        public JDCallBackResponse RefundFullTrace(RefundFullTraceRequest request)
        {
            return JDCallBackBusiness.GetInstance.RefundFullTrace(request);
        }

        /// <summary>
        /// 京东商品回调
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("message/vopCallback")]
        public JDCallBackResponse VopCallBack(VopCallBackRequest request)
        {
            return JDCallBackBusiness.GetInstance.VopCallBack(request);
        }
    }
}