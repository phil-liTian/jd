using Microsoft.AspNetCore.Mvc;

namespace Mc.CardVoucher.Service.HostCore.Controllers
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
