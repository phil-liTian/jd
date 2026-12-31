using Microsoft.AspNetCore.Mvc;

namespace Mallcoo.LiteApp.API.HostCore.Area.Controllers
{
    /// <summary>
    /// 用于检测项目，也完成点火操作
    /// </summary>
    [Route("Test")]
    public class TestController : ApiControllerBase
    {
        [HttpGet]
        [Route("Invoke")]
        public string Invoke()
        {
            return "ok";
        }
    }
}
