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
using System.Web;
using System.Web.Http;

namespace Mc.OpenPlatform.ClientApp.WebApi.Area.Message.Controllers.V1
{
    /// <summary>
    /// 消息推送-车场
    /// </summary>
    [Route("Message/Park/v1")]
    public class ParkController : BaseController
    {
        private static ParkMessageService parkMessageService = new ParkMessageService();

        /// <summary>
        /// 入场发消息  单日50000
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("Enter")]
        public async Task<APIResponse> Enter([FromBody]EnterParam param)
        {
            var result = new APIResponse();
            var basicInfo = GetBasicInfo();

            if (param == null)
            {
                result.Code = ClientCode.ParamsError.GetValue();
                result.Message = ClientCode.ParamsError.GetDesc();
                return result;
            }

            if (string.IsNullOrWhiteSpace(param.ParkCode))
            {
                result.Code = (int)ClientCode.ParamsError;
                result.Message = "参数异常：车场编号";
                return result;
            }

            if (string.IsNullOrWhiteSpace(param.PlateNo))
            {
                result.Code = (int)ClientCode.ParamsError;
                result.Message = "参数异常：车牌号";
                return result;
            }

            if (param.EntryTimes == null)
            {
                result.Code = (int)ClientCode.ParamsError;
                result.Message = "参数异常：入场时间";
                return result;
            }

            long mallID = param.MallID > 0 ? param.MallID : basicInfo.MallID;
            result = await parkMessageService.Enter(mallID, param.ParkCode, HttpUtility.UrlDecode(param.PlateNo, System.Text.Encoding.UTF8),param.EntryTimes);

            return result;

        }
    }
}
