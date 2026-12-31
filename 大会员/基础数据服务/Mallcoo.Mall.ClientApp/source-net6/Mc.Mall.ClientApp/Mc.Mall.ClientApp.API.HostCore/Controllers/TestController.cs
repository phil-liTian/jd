using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.API.HostCore.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class TestController : BaseApiController
    {
        [HttpGet]
        public string Invoke()
        {
            return "OK";
        }

        [HttpGet]
        public string Invoke2()
        {
            return "OK3";
        }
    }
}
 