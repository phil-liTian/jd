using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Text;
using System.Web.Http;

namespace ShoppingMall.Service.HostCore.Controllers
{
    [Route("[controller]/[action]")]
    [ApiController]
    public class TestController : ControllerBase
    {
        /// <summary>
        /// 点火
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public string Invoke()
        {
            return "OK";
        }
    }
}
