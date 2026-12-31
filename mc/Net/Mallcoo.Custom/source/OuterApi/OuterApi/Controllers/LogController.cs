using OuterApi.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;

namespace OuterApi.Controllers
{
    public class LogController : BaseApiController
    {

        [HttpPost]
        public async Task<TraceResponseModel> Info(RequetModel<string> request)
        {
            return new TraceResponseModel() { Code = 1 };
        }
        [HttpPost]
        public async Task<TraceResponseModel> Waring(RequetModel<string> request)
        {
            return new TraceResponseModel() { Code = 1 };
        }
        [HttpPost]
        public async Task<TraceResponseModel> Error(RequetModel<string> request)
        {
            return new TraceResponseModel() { Code = 1 };
        }
    }
}