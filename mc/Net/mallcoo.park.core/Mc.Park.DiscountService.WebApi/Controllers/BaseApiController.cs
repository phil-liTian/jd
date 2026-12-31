using Mc.Mobile.API.Util.Controllers;
using Mc.Park.DiscountService.WebApi.Filter;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Park.DiscountService.WebApi.Controllers
{
    [GlobalException]
    [ApiController]
    [Route("[controller]/[action]")]
    public class BaseApiController : BasicApiController
    {

    }
}
