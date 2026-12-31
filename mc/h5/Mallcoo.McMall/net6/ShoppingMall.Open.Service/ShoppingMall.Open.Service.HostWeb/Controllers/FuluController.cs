using Microsoft.AspNetCore.Mvc;
using ShoppingMall.Open.Business.Fulu;
using ShoppingMall.Open.Business.Fulu.Request;
using System.Text;

namespace ShoppingMall.Open.Service.HostWeb.Controllers
{
    /// <summary>
    /// 福禄相关通知
    /// </summary>
    [Route("fulu")]
    public class FuluController: BaseController
    {
        /// <summary>
        /// 商品变更通知
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("product/notify")]
        public HttpResponseMessage ProductNotify(FuluBaseRequest<FuluProductRequest> request)
        {
            return new HttpResponseMessage { Content = new StringContent(FuluBusiness.GetInstance.ProductNotify(request), Encoding.GetEncoding("UTF-8"), "text/plain") };
        }


        /// <summary>
        /// 订单结果通知
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("order/notify")]
        public HttpResponseMessage OrderNotify(FuluBaseRequest<FuluOrderRequest> request)
        {
            return new HttpResponseMessage { Content = new StringContent(FuluBusiness.GetInstance.OrderNotify(request), Encoding.GetEncoding("UTF-8"), "text/plain") };
        }
    }
}
