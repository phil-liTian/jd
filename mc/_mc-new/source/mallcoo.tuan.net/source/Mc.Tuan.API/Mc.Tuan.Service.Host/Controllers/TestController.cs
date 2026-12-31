using Microsoft.AspNetCore.Mvc;

namespace Mc.Tuan.Service.Host.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class TestController: ControllerBase
    {
        [HttpGet]
        public string Invoke()
        {
            return "OK";
        }
    }
}
