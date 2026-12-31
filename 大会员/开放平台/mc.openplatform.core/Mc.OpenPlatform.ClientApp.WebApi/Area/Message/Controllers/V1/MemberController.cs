using Mc.Mall.Code;
using Mc.OpenPlatform.ClientApp.Code;
using Mc.OpenPlatform.ClientApp.ContractModel;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Message;
using Mc.OpenPlatform.ClientApp.Service.Message;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.OpenPlatform.ClientApp.WebApi.Area.Message.Controllers.V1
{
    /// <summary>
    /// 用户 消息推送
    /// </summary>
    [Route("Message/Member/v1")]
    public class MemberController : BaseController
    {
        private static MemberMessageService memberMessageService = new MemberMessageService();

        /// <summary>
        /// 会员等级变更 单日100
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("ChangeGrade")]
        public async Task<APIResponse> ChangeGrade([FromBody]ChangeGradeParam param)
        {
            if (param == null)
                return ResponseBuilder.Create(ClientCode.ParamsError);

            var basicInfo = GetBasicInfo();
            if (basicInfo == null)
                return ResponseBuilder.Create(ClientCode.BasicInfoIsNull);

            var result = await memberMessageService.ChangeGrade(basicInfo.MallID,param);
            return result;
        }

        /// <summary>
        /// 会员升级提醒
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("UpGrade")]
        public async Task<APIResponse> UpGrade([FromBody]GradeUpParam param)
        {
            if (param == null)
                return ResponseBuilder.Create(ClientCode.ParamsError);

            var basicInfo = GetBasicInfo();
            if (basicInfo == null)
                return ResponseBuilder.Create(ClientCode.BasicInfoIsNull);

            var result = await memberMessageService.UpGrade(basicInfo.MallID, param);
            return result;
        }

        /// <summary>
        /// 会员升级提醒
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("DownGrade")]
        public async Task<APIResponse> DownGrade([FromBody]GradeDownParam param)
        {
            if (param == null)
                return ResponseBuilder.Create(ClientCode.ParamsError);

            var basicInfo = GetBasicInfo();
            if (basicInfo == null)
                return ResponseBuilder.Create(ClientCode.BasicInfoIsNull);

            var result = await memberMessageService.DownGrade(basicInfo.MallID, param);
            return result;
        }
    }
}
