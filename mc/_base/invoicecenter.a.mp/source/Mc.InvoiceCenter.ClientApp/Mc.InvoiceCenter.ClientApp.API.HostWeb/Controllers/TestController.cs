using Mc.InvoiceCenter.ClientApp.Service;
using Mc.InvoiceCenter.ClientApp.Service.ContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.InvoiceCenter.ClientApp.API.HostWeb.Controllers
{
    public class TestController : ApiController
    {
        [HttpGet]
        public HttpResponseMessage Invoke()
        {
            return new HttpResponseMessage { Content = new StringContent("OK", Encoding.UTF8, "text/html") };
        }


        /// <summary>
        /// 兴业太古汇 重开发票
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<HttpResponseMessage> InvokeReOpenInvoice(QueryInvoiceStatusRequest request)
        {
            await InvoiceService.ReOpenInvoice(request);
            return new HttpResponseMessage { Content = new StringContent("OK", Encoding.UTF8, "text/html") };
        }


        [HttpPost]
        public async Task<HttpResponseMessage> ReConfigEmail()
        {
            await InvoiceService.ReConfigEmail();
            return new HttpResponseMessage { Content = new StringContent("OK", Encoding.UTF8, "text/html") };
        }

        /// <summary>
        /// 重置开票时间
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<HttpResponseMessage> ResetInvoiceTime(WxAccessTokenRequest request)
        {
            var ret = await InvoiceService.ResetInvoiceTime(request);
            return new HttpResponseMessage { Content = new StringContent(ret, Encoding.UTF8, "text/html") };
        }


        /// <summary>
        /// 重新出票
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<HttpResponseMessage> RefreshInvoice(RefreshInvoiceRequest request)
        {
            var mids = await InvoiceService.RefreshInvoice(request);
            return new HttpResponseMessage { Content = new StringContent(mids, Encoding.UTF8, "text/html") };
        }

    }
}
