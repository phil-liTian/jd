using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using Mc.OpenPlatform.ClientApp.ContractModel;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Park.Param;

namespace Mc.OpenPlatform.ClientApp.Service.Park
{
    public class ParkingService
    {
        /// <summary>
        /// 一天1000次
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="param"></param>
        /// <returns></returns>
        public async static Task<APIResponse> EnterExitNotify(long mallID, EnterExitNotifyParam param)
        {
            var result = await Mc.Custom.Client.APIClient.GetInstance.ParkingReservationEnterExitNotify(new Custom.ClientApp.Service.ContractModel.Parking.EnterExitNotify()
            {
                MallID = mallID,
                ParkAreaCode = param.ParkAreaCode,
                PlateNo = HttpUtility.UrlDecode(param.PlateNo, System.Text.Encoding.UTF8),
                Time = param.Time,
                Type = param.Type
            });
            return new APIResponse
            {
                Code = result.Code,
                Message = result.Message
            };
        }
    }
}
