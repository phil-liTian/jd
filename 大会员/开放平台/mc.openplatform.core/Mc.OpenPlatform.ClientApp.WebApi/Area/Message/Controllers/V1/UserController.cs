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
    [Route("Message/User/v1")]
    public class UserController : BaseController
    {
        private static UserMessageService messageService = new UserMessageService();


        /// <summary>
        /// 会员积分变更
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("ChangeScore")]
        public async Task<APIResponse> ChangeScore([FromBody]ChangeScoreParam param)
        {
            if (param == null)
                return ResponseBuilder.Create(ClientCode.ParamsError);

            var basicInfo = GetBasicInfo();
            if (basicInfo == null)
                return ResponseBuilder.Create(ClientCode.BasicInfoIsNull);

            var result = await messageService.ChangeScore(basicInfo.MallID,param);

            return result;
        }

        /// <summary>
        /// 消费积分变更
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("Consume/ChangeScore")]
        public async Task<APIResponse> ConsumeChangeScore([FromBody]ConsumeChangeScoreParam param)
        {
            if (param == null)
                return ResponseBuilder.Create(ClientCode.ParamsError);

            var basicInfo = GetBasicInfo();
            if (basicInfo == null)
                return ResponseBuilder.Create(ClientCode.BasicInfoIsNull);

            var result = await messageService.ConsumeChangeScore(basicInfo, param);

            return result;
        }

        /// <summary>
        /// 积分过期提醒 
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("ExpireScore")]
        public async Task<APIResponse> ExpireScore([FromBody]ExpireScoreParam param)
        {
            if (param == null)
                return ResponseBuilder.Create(ClientCode.ParamsError);

            if (param.CurExpireScore<=0 || param.TotalExpireScore<=0)
            {
                return ResponseBuilder.Create(ClientCode.ParamsError, "请传入大于0的积分");
            }
            if (param.ExpireTime< Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd")))
            {
                return ResponseBuilder.Create(ClientCode.ParamsError,"请传入大于当天时间的过期时间");
            }

            var basicInfo = GetBasicInfo();
            if (basicInfo == null)
                return ResponseBuilder.Create(ClientCode.BasicInfoIsNull);

            var result = await messageService.ExpireScore(basicInfo.MallID, param);

            return result;
        }

    }
}
