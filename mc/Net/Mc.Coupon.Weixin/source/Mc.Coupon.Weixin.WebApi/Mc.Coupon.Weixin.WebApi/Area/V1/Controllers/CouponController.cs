using Mc.Coupon.Weixin.ContractModel.V1.Coupon.Model;
using Mc.Coupon.Weixin.ContractModel.V1.Coupon.Param;
using Mc.Coupon.Weixin.WebApi.Business.V1;
using Mc.Coupon.Weixin.WebApi.ContractModel;
using Mc.Coupon.Weixin.WebApi.ContractModel.V1.Coupon;
using Mc.Coupon.Weixin.WebApi.Controllers;
using Mc.Coupon.Weixin.WebApi.Core;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;

namespace Mc.Coupon.Weixin.WebApi.Area.V1.Controllers
{
    /// <summary>
    /// 微信卡券
    /// </summary>
    [RoutePrefix("")]
    public class CouponController : BaseController
    {
        private static CouponBusiness business = new CouponBusiness();

        #region 回调相关
        /// <summary>
        /// 支付通知http应答码为200或204才会当作正常接收，当回调处理异常时，应答的HTTP状态码应为500，或者4xx。
        /// </summary>
        /// <param name="notify"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("Coupon/Operating/V1/Notify")]

        public async Task<HttpResponseMessage> Notify([FromBody]WxNotify notify)
        {
            //判断是不是券使用的通知   不是券使用直接不管，返回成功让微信别再调了
            if (notify.event_type != "COUPON.USE")
            {
                return Request.CreateResponse(HttpStatusCode.OK, new NotifyResponse
                {
                    code = "SUCCESS"
                });
            }
            //判断参数是否都有，参数不符，返回失败，要求微信重推
            if (notify == null || notify.resource == null
                || string.IsNullOrWhiteSpace(notify.resource.ciphertext)
                 || string.IsNullOrWhiteSpace(notify.resource.associated_data)
                  || string.IsNullOrWhiteSpace(notify.resource.nonce))
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, new NotifyResponse
                {
                    code = "ERROR_Parm",
                    message = "参数不符"
                });
            }

            //参数符合，执行解密，逻辑执行失败，重推
            var success = await business.Notify(notify);
            if (!success)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, new NotifyResponse
                {
                    code = "FAILED",
                    message = "处理失败"
                });
            }


            return Request.CreateResponse(HttpStatusCode.OK, new NotifyResponse
            {
                code = "SUCCESS"
            });
        }

        //注：此接口为设置微信券的通知回调地址，切勿瞎调用
        //[HttpPost]
        //[Route("Coupon/Operating/V1/SetNotifyUrl")]
        //public async Task<APIResponse> SetNotifyUrl()
        //{
        //    return await business.SetNotifyUrl(WebConfig.Notify_Url);
        //}
        #endregion

    }
}
