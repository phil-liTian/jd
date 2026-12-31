using Microsoft.AspNetCore.Mvc;

namespace ShoppingMall.Task.DouDian.Cloud.Host.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class TestController : ControllerBase
    {
        [Route("Invoke")]
        [HttpPost]
        [HttpGet]
        public string Invoke()
        {
            return "OK";
        }
    }
}
