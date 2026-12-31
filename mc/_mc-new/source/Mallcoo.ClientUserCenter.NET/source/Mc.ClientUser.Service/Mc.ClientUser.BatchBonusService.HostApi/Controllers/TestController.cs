using Microsoft.AspNetCore.Mvc;

namespace Mc.ClientUser.BatchBonusService.HostApi.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class TestController : ControllerBase
    {
        [HttpGet]
        public string invoke()
        {
            return "ok";
        }
    }
}
