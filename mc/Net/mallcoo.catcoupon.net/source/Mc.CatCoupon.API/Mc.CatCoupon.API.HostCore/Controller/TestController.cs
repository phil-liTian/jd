using Microsoft.AspNetCore.Mvc;

namespace Mc.CatCoupon.API.HostCore.Controllers
{
    [Route("Test")]
    public class TestController: ControllerBase
    {
        [Route("Invoke/")]
        [HttpGet]
        public string Invoke()
        {
            return "OK";
        }
    }
}
