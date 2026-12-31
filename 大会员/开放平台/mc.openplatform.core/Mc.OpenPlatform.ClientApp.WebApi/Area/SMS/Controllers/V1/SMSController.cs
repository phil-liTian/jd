using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;
using Mc.OpenPlatform.ClientApp.ContractModel;
using Mc.OpenPlatform.ClientApp.Code;
using Mc.OpenPlatform.Enum;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.SMS;
using System.Web;

namespace Mc.OpenPlatform.ClientApp.WebApi.Area.SMS.Controllers.V1
{
    /// <summary>
    /// 短信
    /// </summary>
    [Route("SMS/v1")]
    public class SMSController : BaseController
    {
        /// <summary>
        /// 短信服务
        /// </summary>
        private static Service.SMS.SMSService smsService = new Service.SMS.SMSService();

        /// <summary>
        /// 获取验证码
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        [Route("Send/VCode")]
        public async Task<APIResponse<long>> SendVCode([FromBody]SendVCodeParam param)
        {
            if (param == null)
                return ResponseBuilder.Create<long>(ClientCode.ParamsError);

            var basicInfo = GetBasicInfo();
            if (basicInfo == null)
                return ResponseBuilder.Create<long>(ClientCode.BasicInfoIsNull);

            long minutes;
            if (!long.TryParse(Core.WebConfig.SMSExpiredTime, out minutes))
                minutes = 30;
            var result = await smsService.SendVCode(basicInfo.AppID, basicInfo.PublicKey, basicInfo.MallID, param.Mobile, param.SMSType, minutes);
            if (result.Code == (int)ClientCode.Success)
                result.Data = minutes * 60;
            return result;
        }


        /// <summary>
        /// 发送-短消息
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        [Route("Send/Msg")]
        public async Task<APIResponse> SendMsg([FromBody]SendMsgParam param)
        {
            if (param == null || string.IsNullOrEmpty(param.Mobile) || string.IsNullOrEmpty(param.Content))
                return ResponseBuilder.Create(ClientCode.ParamsError);

            var basicInfo = GetBasicInfo();
            if (basicInfo == null)
                return ResponseBuilder.Create(ClientCode.BasicInfoIsNull);

            var result = await smsService.SendMsg(basicInfo, param.Mobile, HttpUtility.UrlDecode(param.Content, System.Text.Encoding.UTF8));
            
            return result;
        }
    }
}
