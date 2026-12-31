using OuterApi.Models.TianJinJoyCity;
using OuterApi.Services;
using System.Web.Mvc;

namespace OuterApi.Controllers
{
    public class TianJinJoyCityController : BaseApiController
    {
        public override object ParamError()
        {
            throw new System.NotImplementedException();
        }

        //TianJinJoyCity
        [Route("TianJinJoyCity/ScoreChangeMegPush")]
        [HttpPost]
        public ScoreChangeMegPushResponse ScoreChangeMegPush(ScoreChangeMegPushRequest request)
        {
            return TianJinJoyCityService.ScoreChangeMegPush(request);
        }
    }
}