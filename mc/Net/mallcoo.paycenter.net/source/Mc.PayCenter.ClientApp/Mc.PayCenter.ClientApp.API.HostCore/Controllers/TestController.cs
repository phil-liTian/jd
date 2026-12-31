using Microsoft.AspNetCore.Mvc;

namespace Mc.PayCenter.ClientApp.API.HostCore.Controllers
{
    public class TestController :   ApiControllerBase
    {
        [HttpGet]
        public string Invoke()
        {
            return "OK";
        }
    }
}
