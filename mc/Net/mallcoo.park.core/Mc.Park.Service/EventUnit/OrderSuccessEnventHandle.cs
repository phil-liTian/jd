using Mc.ClientUser.Service.ContractModel;
using Mc.Park.Entity;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service
{
    public class OrderSuccessEnventHandle : IEventHandle
    {
        public async Task EventHandle(EventUnit eventUnit)
        {
            string authApplyId = string.Empty;
            string uuid = string.Empty;
            Dictionary<string, string> parameters = new Dictionary<string, string>();
            parameters.Add("parkId", eventUnit.ParkID.ToString());
            parameters.Add("parkName", eventUnit.ParkName);
            parameters.Add("carNumber", eventUnit.PlateNo);
            parameters.Add("uid", eventUnit.UID.ToString());
            if (!string.IsNullOrWhiteSpace(eventUnit.HandleInfo))
            {
                JObject info = JObject.Parse(eventUnit.HandleInfo);
                parameters.Add("inTime", (string)info["InTime"]);
                parameters.Add("outTime", (string)info["OutTime"]);
                parameters.Add("cardNo", (string)info["CardNo"]);
                parameters.Add("mobile", (string)info["Mobile"]);
                parameters.Add("name", (string)info["Name"]);
                var parkMinutes = (string)info["ParkMinutes"];
                parameters.Add("parkMinutes", parkMinutes + (!string.IsNullOrWhiteSpace(parkMinutes) ? "分钟" : ""));
                parameters.Add("orderId", (string)info["OrderId"]);
                var parkingFee = (double)info["ParkingFee"];
                parameters.Add("parkingFee", (parkingFee / 100.0).ToString("0.##") + "元");
                var orderPrice = (double)info["OrderPrice"];
                parameters.Add("orderPrice", (orderPrice / 100.0).ToString("0.##") + "元");
                var totalFreeAmount = (double)info["TotalFreeAmount"];
                parameters.Add("totalFreeAmount", (totalFreeAmount / 100.0).ToString("0.##") + "元");
                authApplyId = (string)info["AuthApplyId"];
                uuid = (string)info["Uuid"];
            }

            try
            {
                Mc.MessageCenter2.Client.Std.MessageService.Instance.SendMessageSync(new MessageCenter2.Client.Std.contract.SendMessageRequest
                {
                    Module = "park",
                    Event = "orderSuc",
                    MallId = eventUnit.MallID,
                    Order = new MessageCenter2.Client.Std.contract.OrderCollection
                    {
                        AuthApplyId = authApplyId
                    },
                    UserAuth = new MessageCenter2.Client.Std.contract.UserAuth()
                    {
                        Uuid = uuid,
                        UserId = eventUnit.UID,
                        UserType = 1
                    },
                    Parameters = parameters
                });
            }
            catch { }
        }
    }
}
