using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Promotion.Service.HostCore.Controllers
{
    [Route("[controller]/[action]")]
    public class TestController
    {
        /// <summary>
        /// Invoke
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public string Invoke()
        {
            return "OK";
        }
    }
}
