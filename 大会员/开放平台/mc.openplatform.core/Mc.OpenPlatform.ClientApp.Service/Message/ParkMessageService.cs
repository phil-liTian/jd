using Mc.Mall.Code;
using Mc.OpenPlatform.ClientApp.Code;
using Mc.OpenPlatform.ClientApp.ContractModel;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Message;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.Service.Message
{
    /// <summary>
    /// 推送消息-车场
    /// </summary>
    public class ParkMessageService
    {
        /// <summary>
        /// 车辆入场 单日50000
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<APIResponse> Enter(long mallID, string parkCode, string plateNo, DateTime entryTimes)
        {
            var result = new APIResponse();

            var response = await Mc.Park.Service.Open.Client.ServiceClient.GetInstance.GetParkUserByPlateNoAsync(new Mc.Park.Service.Open.ContractModel.GetParkUserOpenRequest
            {
                MallID = mallID,
                ParkCode = parkCode,
                PlateNo = plateNo,
            });

            if (response.Code != ClientCode.Success.GetValue())
            {
                result.Code = ClientCode.Fail.GetValue();
                result.Message = response.Message; //"调用车场服务失败";
                return result;
            }
            if (response.Data == null)
            {
                return ResponseBuilder.Create(ClientCode.UserIsNullByPlateNo);
            }
            long uid = response.Data.ID;
            if (response.Data.ID == 0)
            {
                var userRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserExpandAsync(new ClientUser.Service.ContractModel.GetUserExpandRequst { CarNo = plateNo,MallID=mallID });
                if (userRes.Code != ClientCode.Success.GetValue())
                {
                    result.Code = ClientCode.Fail.GetValue();
                    result.Message = userRes.Message; //"调用车场服务失败";
                    return result;
                }
                if (userRes.Data == null || userRes.Data.UserID == 0)
                {
                    return ResponseBuilder.Create(ClientCode.UserIsNullByPlateNo);
                }
                uid = userRes.Data.UserID;
            }

            try
            {
                Dictionary<string, string> parameters = new Dictionary<string, string>();
                parameters.Add("parkId", response.Data.ParkID.ToString());
                parameters.Add("parkName", response.Data.ParkName);
                parameters.Add("carNumber", plateNo);
                parameters.Add("enterTime", entryTimes.ToString("yyyy年MM月dd日 HH:mm:ss"));

                MessageCenter2.Client.Std.contract.SendMessageRequest msgRequest = new MessageCenter2.Client.Std.contract.SendMessageRequest()
                {
                    Module = "park",
                    Event = "enter",
                    MallId = mallID,
                    Parameters = parameters,
                    UserAuth = new MessageCenter2.Client.Std.contract.UserAuth() { UserId = uid }
                };
                Mc.MessageCenter2.Client.Std.MessageService.Instance.SendMessageSync(msgRequest);

                result.Code = ClientCode.Success.GetValue();
            }
            catch (Exception ex)
            {
                result.Code = ClientCode.Fail.GetValue();
                result.Message = "推送失败";
            }

            return result;
        }


    }
}
