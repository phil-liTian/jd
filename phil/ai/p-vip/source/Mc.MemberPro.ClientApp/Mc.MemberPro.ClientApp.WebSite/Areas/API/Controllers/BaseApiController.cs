using Mc.MemberPro.ClientApp.WebSite.Filters;
using Mc.Mobile.API.Util.Controllers;
using Mc.Mobile.API.Util.Filters;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace Mc.MemberPro.ClientApp.WebSite.Areas.API.Controllers
{
    /// <summary>
    /// 接口基础控制器
    /// </summary>
    [GlobalConfig]
    [CustomException]
    [ApiController]
    [Route("[area]/[controller]/[action]")]
    [Area("API")]
    public class BaseApiController : BasicApiController
    {
    }
}
