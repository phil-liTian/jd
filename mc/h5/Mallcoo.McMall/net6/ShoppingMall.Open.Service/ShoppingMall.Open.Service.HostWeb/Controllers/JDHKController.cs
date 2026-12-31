using Microsoft.AspNetCore.Mvc;
using ShoppingMall.Open.Business.JDHK;
using ShoppingMall.Open.Business.Model.JD;
using ShoppingMall.Open.Business.Model.JD.POP;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;

namespace ShoppingMall.Open.Service.HostWeb.Controllers
{
    /// <summary>
    /// 京东海库
    /// </summary>
    [Route("JDHK")]
    public class JDHKController : BaseController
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
        [HttpPost("Receive")]
        public string Receive(string sign, string msgtype, string userid, string timestamp)
        {
            string requestStr;
            using (var reader = new StreamReader(Request.Body))
            {
                requestStr = reader.ReadToEnd();
            }
            //string requestStr = Request.Content.ReadAsStringAsync().ConfigureAwait(false).GetAwaiter().GetResult();
            return JDHKBusiness.GetInstance.Receive(requestStr, sign, msgtype, userid, timestamp);
        }

        /// <summary>
        /// 京东海库pop店 商品变更通知
        /// </summary>
        /// <returns></returns>
        [HttpGet("POP/Product/Notify")]
        [HttpPost("POP/Product/Notify")]
        public async Task<JDPOPNotifyResponse> JDPOPProductNotify(JDPOPNotifyRequest request) {
            var currentRequest = HttpContext.Request;
            using var reader = new StreamReader(currentRequest.Body);
            var content = await reader.ReadToEndAsync();
            return JDHKBusiness.GetInstance.JDPOPNotify(content, request, 1);
        }


        /// <summary>
        /// 京东海库pop店 商品价格变更通知
        /// </summary>
        /// <returns></returns>
        [HttpGet("POP/Price/Notify")]
        [HttpPost("POP/Price/Notify")]
        public async Task<JDPOPNotifyResponse> JDPOPPriceNotify(JDPOPNotifyRequest request)
        {
            var currentRequest = HttpContext.Request;
            using var reader = new StreamReader(currentRequest.Body);
            var content = await reader.ReadToEndAsync();
            return JDHKBusiness.GetInstance.JDPOPNotify(content,request, 2);
        }

    }
}