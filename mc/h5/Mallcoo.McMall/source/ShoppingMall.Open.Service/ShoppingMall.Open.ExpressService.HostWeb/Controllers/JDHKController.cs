using ShoppingMall.Open.Business.JDHK;
using ShoppingMall.Open.Business.Model.JD;
using ShoppingMall.Open.Business.Model.JD.POP;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;

namespace ShoppingMall.Open.ExpressService.HostWeb.Controllers
{
    /// <summary>
    /// 京东海库
    /// </summary>
    [RoutePrefix("JDHK")]
    public class JDHKController : ApiController
    {
        /// <summary>
        /// 接收海库回调
        /// </summary>
        /// <param name="requestStr"></param>
        /// <param name="sign"></param>
        /// <param name="msgtype"></param>
        /// <param name="userid"></param>
        /// <param name="timestamp"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("Receive")]
        public string Receive(string sign, string msgtype, string userid, string timestamp)
        {
            string requestStr = Request.Content.ReadAsStringAsync().ConfigureAwait(false).GetAwaiter().GetResult();
            return JDHKBusiness.GetInstance.Receive(requestStr, sign, msgtype, userid, timestamp);
        }

        /// <summary>
        /// 京东海库pop店 商品变更通知
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [HttpPost]
        [Route("POP/Product/Notify")]
        public async Task<JDPOPNotifyResponse> JDPOPProductNotify(JDPOPNotifyRequest request) {
            return JDHKBusiness.GetInstance.JDPOPNotify(await Request.Content.ReadAsStringAsync(), request, 1);
        }


        /// <summary>
        /// 京东海库pop店 商品价格变更通知
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [HttpPost]
        [Route("POP/Price/Notify")]
        public async Task<JDPOPNotifyResponse> JDPOPPriceNotify(JDPOPNotifyRequest request)
        {
            return JDHKBusiness.GetInstance.JDPOPNotify(await Request.Content.ReadAsStringAsync(),request, 2);
        }

    }
}