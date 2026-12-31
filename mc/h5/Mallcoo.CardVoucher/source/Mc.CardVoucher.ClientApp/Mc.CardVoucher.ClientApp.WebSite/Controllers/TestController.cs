using Microsoft.AspNetCore.Mvc;

namespace Mc.CardVoucher.ClientApp.WebSite.Controllers
{
    [Route("test")]
    public class TestController : ControllerBase
    {
        [HttpGet]
        [Route("invoke")]
        public string Invoke()
        {
            return "OK";
        }
    }
}