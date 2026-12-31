using Microsoft.AspNetCore.Mvc;

namespace Mc.ClientUser.Service.HostCore.Controllers
{
    public class TestController : BaseApiController
    {
        [HttpGet]
        public string Invoke()
        {
            return "OK";
        }
        [HttpGet]
        public async Task<string> MallCardTest()
        {
            await TestService.MallCardTest();
            return "OK";
        }
    }
}

