using Microsoft.AspNetCore.Mvc;
using System.Web.Http;

namespace ShoppingMall.Service.HostCore.Controllers
{
    [Filter.ApiExceptionFilter]
    [ApiController]
    public class BaseApiController : ControllerBase
    {
    }
}
