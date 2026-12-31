using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Mc.OpenPlatform.Aigc.WebApi.Controllers
{
    [Route("Test")]
    public class TestController : Controller
    {
        [HttpGet]
        [HttpPost]
        [Route("Invoke")]
        [AllowAnonymous]
        public string Invoke()
        {
            return "OK";
        }

    }
}
