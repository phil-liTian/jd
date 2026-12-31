using Mc.Mall.Code;
using Mc.Park.ClientApp.WebApi.Filter;
using Mc.Park.Service.ContractModel;
using Microsoft.AspNetCore.Mvc;
using Raven.AspNetCore.WebApiExtensions.Tracing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Park.ClientApp.WebApi.Controllers
{
    public class CCBETCController : BaseApiController
    {
        [HttpGet]
        [HttpPost]
        public async Task<string> CallbackPost(ETCCallBackRequest request)
        {
            return "ok";
        }

        [HttpGet]
        [HttpPost]
        public async Task<string> Callback(string param)
        {
            return "ok";
        }


        [HttpGet]
        [HttpPost]
        [NonTracing]
        /// <summary>
        /// Test
        /// </summary>
        /// <returns></returns>
        public string Invoke()
        {
            return "OKInvoke";
        }
    }
}
