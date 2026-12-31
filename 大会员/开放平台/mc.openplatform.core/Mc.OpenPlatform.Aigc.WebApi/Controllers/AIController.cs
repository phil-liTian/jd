using Mc.OpenPlatform.Aigc.WebApi.Core;
using Mc.OpenPlatform.ClientApp.Code;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Basic;
using Mc.OpenPlatform.Service2.ContractModel.DTO.Service.Model;
using Mc.OpenPlatform.Service2.ContractModel.DTO.Service.Param;
using Microsoft.AspNetCore.Mvc;
using Mc.Web.Util;
using Newtonsoft.Json;
using System.Net;
using System.Text;

namespace Mc.OpenPlatform.Aigc.WebApi.Controllers
{
    public class AIController : BaseController
    {
        private static string ScenarioIdNo = "";
        [Route("ai")]
        public IActionResult AI([FromBody] GetChatRequest data)
        {
            var url = HttpContext.Request.Path.Value;

            //重定向判断
            var isRedirect = "0";
            bool hasRedirect = HttpContext.Request.Headers.ContainsKey("IsRedirect");

            if (hasRedirect)
            {
                var values = Request.Headers.GetValue(nameof(WebConfig.IsRedirect));
                isRedirect = values.FirstOrDefault();
            }

            var basicInfo = GetBasicInfo();

            string traceId = basicInfo.Mc_LogTraceID;
            return new PushStreamResult("application/json", async (outputStream, context) =>
            {
                await CallChat(outputStream, data, traceId);
            });
        }

        /// <summary>
        /// 转发Chat
        /// </summary>
        /// <param name="res"></param>
        /// <param name="request"></param>
        [HttpPost("chat")]
        public async Task CallChat([FromServices] Stream stream, [FromBody] GetChatRequest request, [FromQuery] string traceId)
        {
            await AigcChatService.GetInstance.Chat(stream, request, traceId);
        }

    }
}
