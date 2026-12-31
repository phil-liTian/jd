using Mc.Mall.Code;
using Mc.OpenPlatform.ClientApp.Code;
using Mc.OpenPlatform.ClientApp.ContractModel;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Park.Param;
using Mc.OpenPlatform.ClientApp.Service.Park;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.OpenPlatform.ClientApp.WebApi.Area.Customization.Park.Controllers.V1
{
    [Route("Customization/Park/Reservation/v1")]
    public class ReservationController : BaseController
    {
        /// <summary>
        /// 一天1000次，
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("EnterExitNotify")]
        public async Task<APIResponse> EnterExitNotify([FromBody]EnterExitNotifyParam param)
        {
            var result = new APIResponse();
            var basicInfo = GetBasicInfo();

            if (param == null)
            {
                result.Code = ClientCode.ParamsError.GetValue();
                result.Message = ClientCode.ParamsError.GetDesc();
                return result;
            }


            if (string.IsNullOrEmpty(param.ParkAreaCode))
            {
                result.Code = (int)ClientCode.ParamsError;
                result.Message = "参数异常：预约区域编号为空";
                return result;
            }
            if (string.IsNullOrEmpty(param.PlateNo))
            {
                result.Code = (int)ClientCode.ParamsError;
                result.Message = "参数异常：车牌号为空";
                return result;
            }
            if (string.IsNullOrEmpty(param.Time))
            {
                result.Code = (int)ClientCode.ParamsError;
                result.Message = "参数异常：时间为空";
                return result;
            }

            result = await ParkingService.EnterExitNotify(basicInfo.MallID, param);

            return result;
        }
    }
}
