using Mc.Park.Entity;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service
{
    public class BindCarEnventHandle : IEventHandle
    {
        protected Lazy<BindCarService> bindCarService = new Lazy<BindCarService>(() => { return new BindCarService(); });
        

        public async Task EventHandle(EventUnit eventUnit)
        {
            string authApplyId = string.Empty;
            Dictionary<string, string> parameters = new Dictionary<string, string>();
            parameters.Add("carNumber", eventUnit.PlateNo);
            parameters.Add("uid", eventUnit.UID.ToString());
            if (!string.IsNullOrWhiteSpace(eventUnit.HandleInfo))
            {
                JObject info = JObject.Parse(eventUnit.HandleInfo);
                parameters.Add("mobile", (string)info["Mobile"]);
                parameters.Add("cardNo", (string)info["CardNo"]);
                parameters.Add("name", (string)info["Name"]);
                parameters.Add("bindTime", (string)info["BindTime"]);
                //parameters.Add("rights", (string)info["Rights"]);
                authApplyId = (string)info["AuthApplyId"];
            }

            try
            {
                string rights = string.Empty;
                
                var res = await bindCarService.Value.GetOfflineOrderRecordByUID(eventUnit.MallID, eventUnit.UID);
                if (res.Code == 1)
                {
                    var tempName = res.Data.OrderRecordName;
                    if (tempName?.Count > 0)
                    {
                        rights = string.Join(",", tempName.Select(x => x.Value).ToArray());
                    }
                }
                parameters.Add("rights", rights);
            }
            catch { }

            try
            {
                Mc.MessageCenter2.Client.Std.MessageService.Instance.SendMessageSync(new MessageCenter2.Client.Std.contract.SendMessageRequest
                {
                    Module = "park",
                    Event = "bindCar",
                    MallId = eventUnit.MallID,
                    Order = new MessageCenter2.Client.Std.contract.OrderCollection
                    {
                        AuthApplyId = authApplyId
                    },
                    UserAuth = new MessageCenter2.Client.Std.contract.UserAuth()
                    {
                        UserId = eventUnit.UID,
                        UserType = 1
                    },
                    Parameters = parameters
                });
            }
            catch{}
        }
    }
}
