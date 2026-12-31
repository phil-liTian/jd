using Mc.Mall.Code;
using Mc.Park.Service.ContractModel;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Park.Service.WebApi.Controllers
{
    public class TestController : BaseApiController
    {
        /// <summary>
        /// Test
        /// </summary>
        /// <returns></returns>
        [HttpGet] 
        public string Invoke()
        {
            return "OK";
        }

        public async Task<string> GetTokenTest()
        {
            var res = await new CUPCarService().GetToken();
            return res.Data + " |" + res.Message;
        }

        public async Task<string> GetSignTest()
        {
            var res = await new CUPCarService().GetSign(10008, "2019052116154987938", "201905211614");
            
            return res.Data +" |"+ res.Message;
        }

        public async Task<string> UnSignTest()
        {
            var res = await new CUPCarService().UnSign(10008, "2019052116154987938");
            return res.Message;
        }

        [HttpGet]
        public async Task<string> RecoverInterfaceTest()
        {
            await new CUPCarService().RecoverInterface();
            return "ok";
        }
    }
}
