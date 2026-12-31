using Microsoft.AspNetCore.Mvc;

namespace Mc.ClientUser.MallCardSNSService.HostApi.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class TestController : ControllerBase
    {
        [HttpGet]
        public string Invoke()
        {
            return "OK";
        }
    }
}
