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
    public class CarInEnventHandle : IEventHandle
    {
        public async Task EventHandle(EventUnit eventUnit)
        {
            Dictionary<string, string> parameters = new Dictionary<string, string>();
            parameters.Add("parkId", eventUnit.ParkID.ToString());
            parameters.Add("parkName", eventUnit.ParkName);
            parameters.Add("carNumber", eventUnit.PlateNo);
            parameters.Add("uid", eventUnit.UID.ToString());
            if (!string.IsNullOrWhiteSpace(eventUnit.HandleInfo))
            {
                JObject info = JObject.Parse(eventUnit.HandleInfo);
                parameters.Add("enterTime", (string)info["EnterTime"]);
            }

            try
            {
                string mobile = string.Empty;
                string cardNo = string.Empty;
                string name = string.Empty;

                #region 用户信息
                UserGetResponse user = new UserGetResponse();
                MallCardGetResponse mallCard = new MallCardGetResponse();
                MallCardCModel mallCardRes = null;

                //获取会员卡
                mallCard = await ClientUser.Service.StandardClient.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest() { MallID = eventUnit.MallID, UserID = eventUnit.UID, ISRealBonus = false });
                if (mallCard.Code == 1 && mallCard.Data != null && mallCard.Data.SyncState == ClientUser.Enum.SyncState.Success)
                {
                    mallCardRes = mallCard.Data;
                    if (mallCardRes != null)
                    {
                        cardNo = mallCardRes.CardNo;
                        mobile = mallCardRes.Mobile;
                    }
                }
                //获取用户
                user = await ClientUser.Service.StandardClient.APIClient.GetInstance.GetUserAsync(new UserGetRequest() { MallID = eventUnit.MallID, UID = eventUnit.UID });
                if (user != null && user.Data != null)
                {
                    if (string.IsNullOrWhiteSpace(mobile))
                    {
                        mobile = user.Data.Mobile;
                    }
                    name = user.Data != null ? (!string.IsNullOrWhiteSpace(user.Data.UserName) ? user.Data.UserName : user.Data.NickName) : "";
                }
                

                #endregion
                parameters.Add("cardNo", cardNo);
                parameters.Add("mobile", mobile);
                parameters.Add("name", name);
            }
            catch {}

            try
            {
                Mc.MessageCenter2.Client.Std.MessageService.Instance.SendMessageSync(new MessageCenter2.Client.Std.contract.SendMessageRequest
                {
                    Module = "park",
                    Event = "enter",
                    MallId = eventUnit.MallID,
                    UserAuth = new MessageCenter2.Client.Std.contract.UserAuth()
                    {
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
