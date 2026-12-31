using Microsoft.AspNetCore.Mvc;

namespace Mc.PayCenter.TaskService.WebApi.Controllers
{
    [Route("[controller]/[action]")]
    public class TestController : ApiControllerBase
    {
        [HttpGet]
        public string Invoke() => "OK";
    }
}
