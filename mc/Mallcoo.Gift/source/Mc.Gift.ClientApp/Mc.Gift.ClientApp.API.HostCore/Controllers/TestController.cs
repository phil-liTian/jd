using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;
using Mc.Gift.ClientApp.Service;
using Mc.Gift.Entity;

namespace Mc.Gift.ClientApp.API.HostCore.Controllers
{
    public class TestController : BaseApiController
    {
        [HttpGet]
        public string Invoke()
        {
            return "OK";
        }
    }
}
