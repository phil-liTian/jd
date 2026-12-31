using Microsoft.AspNetCore.Mvc;

namespace Mc.ClientUser.CRMEventBusTaskService.WebApi.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class TestController : ControllerBase
    {
        [HttpGet]
        public string Invoke() => "OK";
    }
}
