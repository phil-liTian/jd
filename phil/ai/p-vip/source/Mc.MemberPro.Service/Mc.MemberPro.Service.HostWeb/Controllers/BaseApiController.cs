using Microsoft.AspNetCore.Mvc;
using Raven.AspNetCore.WebApiExtensions.Tracing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace Mc.MemberPro.Service.HostCore.Controllers
{
    /// <summary>
    /// 基础控制器
    /// </summary>
    //[Tracing]
    [ApiController]
    public class BaseApiController : ControllerBase
    {

    }
}
