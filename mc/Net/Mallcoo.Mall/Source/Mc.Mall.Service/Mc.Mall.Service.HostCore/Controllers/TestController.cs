using Mc.Mall.Service.ContractModel;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Mall.Service.HostCore.Controllers
{
    public class TestController : BaseApiController
    {
        [HttpPost]
        [HttpGet]
        public string Invoke()
        {
            return "OK";
        }
        [HttpGet]
        public string Index()
        {
            return "OK2";
        }

        [HttpGet]
        public PQRResponse Index2()
        {
            return new PQRResponse();
        }

        [HttpGet]
        public string Index3()
        {
            //var result=PQRService.GetParkConfig(86);

            //return JsonConvert.SerializeObject(result);

            return PQRService.GetParkUrl2(86);
        }

        [HttpGet]
        public string Index4()
        {
            long mallid = 86;

            return mallid.GetConfig("ParkUrl");
        }

        [HttpGet]
        public string Index5(string secneId)
        {
            var result= PQRService.GetPQRSceneById(secneId).Result;
            return JsonConvert.SerializeObject(result);
        }
    }
}
