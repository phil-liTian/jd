using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Mc.Mall.ClientApp.Service.ContractModel;

namespace Mc.Mall.ClientApp.API.HostCore.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class TestController
    {
        [HttpGet]
        public string Invoke()
        {
            return "OK";
        }


        [HttpGet]
        [HttpPost]
        public ResponseModel RefundCode()
        {
            return new ResponseModel()
            {
                Code = 998899,
                Message = "活动域名已发生变更，详情请咨询商场"
            };
        }

        [HttpGet]
        [HttpPost]
        public ResponseModel RefundTest(string msg="")
        {
            return new ResponseModel()
            {
                Code = 0,
                Message = msg
            };
        }
    }
}
