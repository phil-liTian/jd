using System.Web.Http;
using Mallcoo.LiteApp.MP.Models;
using System.Threading.Tasks;
using Mallcoo.LiteApp.Service;
using System.Net.Http;
using Mallcoo.LiteApp.MP.Core;
using Microsoft.AspNetCore.Mvc;

namespace Mallcoo.LiteApp.MP.Controllers.Api
{
    public class WxMiniAppCodeApiController : BasicApiController
    {
        private WxMiniAppCodeService _appCodeService = new WxMiniAppCodeService();
        [HttpPost]
        public async Task<ResponseModel<string>> GetCode(
            GetWxMiniAppWxaCodePathRequest request)
        {
            var result = new ResponseModel<string>()
            {
                Code = 1,
                Data = string.Empty
            };
            result.Data = await _appCodeService.GetPathWxaCode(request.MiniAppId, WebConfig.MiniAppMainPath, request.Path);
            return result;
        }

    }
}