using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Mc.Settlement.Service.ContractModel;
using Microsoft.AspNetCore.Mvc;
using Raven.AspNetCore.WebApiExtensions.Tracing;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Mc.Settlement.Service.HostWeb.Controllers
{
    [Route("[controller]/[action]")]
    [ApiController]
    public class TestController : ControllerBase
    {
        private TestService _testService;
        public TestController(TestService testService)
        {
            _testService = testService;
        }
        // GET api/<controller>/5
        [HttpGet]
        public string invoke()

        {
            return "ok";
        }
        [HttpGet]
        public async Task<string> RefreshMchNo(int id)
        {
            try
            {
                switch (id)
                {
                    case 1:
                        await _testService.RefreshCashPoolingMchNo();
                        break;
                    case 2:
                        await _testService.RefreshCashPoolingDetailMchNo();
                        break;
                    case 3:
                        await _testService.RefreshBusinessCashDetailMchNo();
                        break;
                    case 4:
                        await _testService.RefreshBusinessUseDetailMchNo();
                        break;
                }
                return "OK";
            }
            catch (Exception ex)
            {
                return ex.ToString();
            }
        }
    }
}
