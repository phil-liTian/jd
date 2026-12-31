
using Mc.OpenPlatform.ClientApp.ContractModel;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Message.Param;
using Mc.OpenPlatform.ClientApp.Service.Message;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;
using Mc.OpenPlatform.ClientApp.Code;

namespace Mc.OpenPlatform.ClientApp.WebApi.Area.Message.Controllers.V1
{
    /// <summary>
    /// 微信
    /// </summary>
    [Route("Message/Weixin/v1")]
    public  class WeixinController : BaseController
    {
        [HttpPost]
        [Route("SendTM")]
        public async Task<APIResponse> SendTemplateMessage([FromBody]WeiXinTemplateMsgParam param)
        {
            if (param == null)
                return ResponseBuilder.Create(ClientCode.ParamsError);

            var basicInfo = GetBasicInfo();
            if (basicInfo == null)
                return ResponseBuilder.Create(ClientCode.BasicInfoIsNull);
            if (basicInfo.MallID <= 0)
            {
                return ResponseBuilder.Create(ClientCode.ParamsError);
            }
            var result=await WeiXinMessageService.Instance.SendTemplateMessage(param, basicInfo.MallID);
            return result;
        }
    }
}
