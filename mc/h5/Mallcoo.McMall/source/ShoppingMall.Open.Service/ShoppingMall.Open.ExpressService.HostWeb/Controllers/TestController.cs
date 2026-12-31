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
    /// test
    /// </summary>
    public class TestController : ApiController
    {
        /// <summary>
        /// test/invoke
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("test/invoke")]
        public HttpResponseMessage Invoke()
        {
            return new HttpResponseMessage { Content = new StringContent("ok", Encoding.GetEncoding("UTF-8"), "text/plain") }; ;
        }
    }
}
