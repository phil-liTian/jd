using System.Net.Http;
using System.Text;
using System.Web.Http;

namespace ShoppingMall.Service.HostCore.Controllers
{
    public class TestController :ApiController
    {
        /// <summary>
        /// 点火
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public HttpResponseMessage Invoke()
        {
            HttpResponseMessage responseMessage = new HttpResponseMessage { Content = new StringContent("OK", Encoding.GetEncoding("UTF-8"), "text/plain") };

            return responseMessage;
        }
    }
}
