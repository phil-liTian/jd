using Mc.OpenPlatform.Client.Auth.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace Mc.OpenPlatform.Client.Auth.Controllers
{
    /// <summary>
    /// 
    /// </summary>
    [Route("Test2/v1")]
    [OpenAuthCheck("Custom")]
    public class Test2Controller : OpenAuthController
    {
        [HttpGet]
        [Route("Invoke")]
        public string Invoke()
        {
            return "OK";
        }

        [HttpGet]
        [AllowAnonymous]
        [Route("Invoke2")]
        public string Invoke2()
        {
            return "OK";
        }


    }
}
