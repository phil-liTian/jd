using Mc.Mobile.API.Util.Controllers;
using Mc.Mobile.API.Util.Filters;
using Mc.Mobile.API.Util.Models;
using Mc.Promotion.Service.ContractModel;
using Mc.Promotion.WebAPP.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Promotion.WebAPP.API.HostCore.Controllers
{
    public class TestController : BasicApiController
    {
        private static TestService testService = new TestService();

        [HttpGet]
        public string Invoke()
        {
            return "OK";
        }

        [HttpGet]
        public string F5()
        {
            return "OK";
        }

        [HttpPost]
        [CheckUserToken]
        public async Task<TestResponse> GetTest([FromBody]TestRequest request)
        {
            return await testService.GetTest(request);
        }
    }
}
