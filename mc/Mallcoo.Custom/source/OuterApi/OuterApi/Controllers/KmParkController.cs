using OuterApi.Services;
using System.Net.Http;
using System.Web.Http;

namespace OuterApi.Controllers
{
    public class KmParkController : BaseApiController
    {
        // GET: KmPark
        //[Route("Park/Invoke")]
        //[HttpPost]
        //public HttpResponseMessage Invoke(ParkReqData park)
        //{
        //    return KmParkService.httpInvoke(park);
        //}
        [Route("Park/Invoke")]
        [HttpPost]
        public ParkResultData Invoke(ParkReqData park)
        {
            return KmParkService.httpInvoke(park);
        }

        public override object ParamError()
        {
            throw new System.NotImplementedException();
        }
    }
}