using Microsoft.AspNetCore.Mvc;

namespace Mc.Incentive.ClientApp.WebSite.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class TestController : Controller
    {
        [HttpGet]
        public string Invoke()
        {
            return "OK";
        }
    }
}