using Mc.Mobile.API.Util.Controllers;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Incentive.ClientApp.WebSite.Areas.API.Controllers
{
    /// <summary>
    /// 接口基础控制器
    /// </summary>
    [ApiController]
    [Route("[area]/[controller]/[action]")]
    [Area("API")]
    public class BaseApiController : BasicApiController
    {

    }
}