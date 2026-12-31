using ShoppingMall.Open.Business.Fulu;
using ShoppingMall.Open.Business.Fulu.Request;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Web.Http;

namespace ShoppingMall.Open.ExpressService.HostWeb.Controllers
{
    /// <summary>
    /// 福禄相关通知
    /// </summary>
    [RoutePrefix("fulu")]
    public class FuluController : ApiController
    {
        /// <summary>
        /// 商品变更通知
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("product/notify")]
        public HttpResponseMessage ProductNotify(FuluBaseRequest<FuluProductRequest> request)
        {
            return new HttpResponseMessage { Content = new StringContent(FuluBusiness.GetInstance.ProductNotify(request), Encoding.GetEncoding("UTF-8"), "text/plain") };
        }


        /// <summary>
        /// 订单结果通知
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("order/notify")]
        public HttpResponseMessage OrderNotify(FuluBaseRequest<FuluOrderRequest> request)
        {
            return new HttpResponseMessage { Content = new StringContent(FuluBusiness.GetInstance.OrderNotify(request), Encoding.GetEncoding("UTF-8"), "text/plain") };
        }
    }
}
