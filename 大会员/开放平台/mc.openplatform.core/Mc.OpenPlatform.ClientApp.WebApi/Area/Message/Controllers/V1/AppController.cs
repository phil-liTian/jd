using Mc.OpenPlatform.ClientApp.Code;
using Mc.OpenPlatform.ClientApp.ContractModel;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Message;
using Mc.OpenPlatform.ClientApp.Service.Message;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.OpenPlatform.ClientApp.WebApi.Area.Message.Controllers.V1
{
    /// <summary>
    /// App
    /// </summary>
    [Route("Message/App/v1")]
    public class AppController : BaseController
    {
        static MemberMessageService memberMessageService = new MemberMessageService();

        /// <summary>
        /// app批量推送消息
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("BatchPushMessage")]
        public Task<ContractModel.APIResponse> BatchPushMessage([FromBody]AppBatchPushMsgParam param)
        {
            if (param == null || param.MobileList?.Count < 1)
                return Task.FromResult(ResponseBuilder.Create(ClientCode.ParamsError));

            var basicInfo = GetBasicInfo();
            if (basicInfo == null)
                return Task.FromResult(ResponseBuilder.Create(ClientCode.BasicInfoIsNull));

            return Task.FromResult(new ContractModel.APIResponse() { Code = (int)ClientCode.Success });
        }
    }
}
