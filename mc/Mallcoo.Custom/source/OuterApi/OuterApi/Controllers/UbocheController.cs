using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;
using OuterApi.Filters;
using Newtonsoft.Json;
using OuterApi.Controllers.Interface;
using OuterApi.Common;
using Newtonsoft.Json.Linq;
using OuterApi.Models.Uboche;

namespace OuterApi.Controllers
{
    /// <summary>
    /// 悠泊
    /// </summary>
    [RoutePrefix("uboche")]
    public class UbocheController : ApiController
    {
        readonly Lazy<Services.UbocheService> UbocheService = new Lazy<Services.UbocheService>();
        [Route("api/{mallcooMallId}")]
        [HttpPost]
        public async Task<IHttpActionResult> API(long mallcooMallId, [FromBody] BaseRequest request)
        {
            await UbocheService.Value.API(mallcooMallId, request.status_data);
            return ResponseMessage(new HttpResponseMessage(System.Net.HttpStatusCode.OK) { Content = new StringContent("success") });
        }
    }
}