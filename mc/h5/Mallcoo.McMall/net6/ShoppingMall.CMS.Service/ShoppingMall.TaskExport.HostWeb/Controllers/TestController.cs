using Microsoft.AspNetCore.Mvc;

namespace ShoppingMall.TaskExport.HostWeb.Controllers
{
    /// <summary>
    /// test controller
    /// </summary>
    [Route("[controller]/[action]")]
    [ApiController]
    public class TestController : ControllerBase
    {
        /// <summary>
        /// invoke
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public string Invoke()
        {
            return "OK";
        }
    }
}
