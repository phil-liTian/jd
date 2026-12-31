using Mc.MPUserIdentity.AuthService.HostCore.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace Mc.MPUserIdentity.AuthService.HostCore.Controllers
{
    [TracingLog]
    [CheckToken]
    public class BaseApiController : ApiController
    { 
        /// <summary>
        /// 用户Token
        /// </summary>
        public string Token { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public BaseApiController()
            : base()
        {
        }
    }
}
