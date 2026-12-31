using Mc.Tuan.API.ContractModel.Common;
using Mc.Tuan.Code;
using Mc.Tuan.Util;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Tuan.API.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class CommonController : ControllerBase
    {
        [HttpPost]
        [HttpGet]
        public ServerTimeResponse ServerTime(ServerTimeRequest request)
        {
            return ResponseBuilder.CreateCustomResponse<ServerTimeResponse, long>(APIResponseCode.Success, Mc.Tuan.Util.Common.ConvertDateTimeInt(DateTime.Now));
        }
    }
}
