using ShoppingMall.Entity;
using ShoppingMall.Open.Business.XKCUN;
using ShoppingMall.Open.ExpressService.HostWeb.Model.XKCUN;
using System.Net.Http;
using System.Text;
using System.Web.Http;

namespace ShoppingMall.Open.ExpressService.HostWeb.Controllers
{
    /// <summary>
    /// 享库存相关回调接口
    /// </summary>
    [RoutePrefix("xkcun")]
    public class XKCUNController : ApiController
    {

        /// <summary>
        /// 回调成功返回代码
        /// </summary>
        private string SuccessCode = "SUCCESS";

        /// <summary>
        /// 回调失败返回代码
        /// </summary>
        private string ErrorCode = "ERROR";

        /// <summary>
        /// 商品相关变更回调
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("product/callback")]
        public HttpResponseMessage ProductCallBack(XKCUNProductCallBack request)
        {
            if (request == null)
            {
                return XKCUNResult.Result(ErrorCode);
            }
            XKCUNBusiness.GetInstance.SaveTask(request);
            return XKCUNResult.Result(SuccessCode);
        }

        /// <summary>
        /// 订单支付回调
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("orderpay/callback")]
        public HttpResponseMessage OrderPayCallBack(XKCUNOrderPayCallBack request)
        {
            if (request == null) { return XKCUNResult.Result(ErrorCode); }
            XKCUNBusiness.GetInstance.SaveTask(request);
            return XKCUNResult.Result(SuccessCode);
        }

        /// <summary>
        /// 核销通知
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("verify/notification")]
        public HttpResponseMessage CodeVerifyCallBack(XKCUNCodeVerifyNotification request)
        {
            if (request == null) { return XKCUNResult.Result(ErrorCode); }
            XKCUNBusiness.GetInstance.SaveTask(request);
            return XKCUNResult.Result(SuccessCode);
        }

        /// <summary>
        /// 退款回调
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("refund/callback")]
        public HttpResponseMessage RefundCallBack(XKCUNRefundCallBack request)
        {
            if (request == null) { return XKCUNResult.Result(ErrorCode); }
            XKCUNBusiness.GetInstance.SaveTask(request);
            return XKCUNResult.Result(SuccessCode);
        }

        /// <summary>
        /// 出券通知
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("codesend/notification")]
        public HttpResponseMessage CodeSendNotification(XKCUNCodeSendNotification request)
        {
            if (request == null) { return XKCUNResult.Result(ErrorCode); }
            XKCUNBusiness.GetInstance.SaveTask(request);
            return XKCUNResult.Result(SuccessCode);
        }
    }
}
