using Mc.ClientUser.Service.ContractModel;
using Microsoft.AspNetCore.Mvc;

namespace Mc.ClientUser.Service.HostWeb.Controllers
{
    public class SMSController : BaseApiController
    {
        /// <summary>
        /// 验证短信验证码正确性
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<VerSMSCodeResponse> VerSMSCode(VerSMSCodeRequest request)
        {
            return await SMSService.VerSMSCode(request);
        }
        /// <summary>
        /// 发送短信验证码
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<SendSMSCodeResponse> SendSMSCode(SendSMSCodeRequest request)
        {
            return await SMSService.SendSMSCode(request);
        }
    }
}
