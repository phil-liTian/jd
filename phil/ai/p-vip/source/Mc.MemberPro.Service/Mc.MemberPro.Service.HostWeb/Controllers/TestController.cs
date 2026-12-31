using Mc.ClientUser.Service.ContractModel;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Web;
using System.Web.Http;

namespace Mc.MemberPro.Service.HostCore.Controllers
{
    [ApiController]
    [Route("Test")]
    public class TestController : ControllerBase
    {
        /// <summary>
        /// 点火
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("Invoke")]
        public string Invoke()
        {
            return "OK";
        }
    }
}