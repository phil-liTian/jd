using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Web.Http;

namespace Mc.MemberPro.Taskz.Service.HostWeb.Controllers
{
    /// <summary>
    /// test
    /// </summary>
    [Route("Test")]
    [ApiController]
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