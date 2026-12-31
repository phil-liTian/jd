using System.Web.Http;

namespace ShoppingMall.Service.HostCore.Controllers
{
    [Filter.TracingLog]
    [Filter.ApiExceptionFilter]
    public class BaseApiController : ApiController
    {
    }
}
