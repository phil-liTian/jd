using Mc.MessageCenter2.Client.Std;
using Mc.Park.Entity;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service
{
    public class UnbindCarEnventHandle : IEventHandle
    {
        public static BaseRepository.ParkExternCallRepo parkExternCallRepo = RepositoryContainer.Resolve<BaseRepository.ParkExternCallRepo>();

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
                parameters.Add("unbindTime", (string)info["UnbindTime"]);
                string type = (string)info["Type"];
                switch (type)
                {
                    case "1":
                        type = "C端";
                        break;
                    case "2":
                        type = "后台";
                        break;
                }
                parameters.Add("type", type);
                parameters.Add("reason", (string)info["Reason"]);
                authApplyId = (string)info["AuthApplyId"];
            }

            try
            {
                MessageService.Instance.SendMessageSync(new MessageCenter2.Client.Std.contract.SendMessageRequest
                {
                    Module = "park",
                    Event = "unbidnCar",
                    MallId = eventUnit.MallID,
                    Order = new  MessageCenter2.Client.Std.contract.OrderCollection
                    {
                        AuthApplyId = authApplyId
                    },
                    UserAuth = new MessageCenter2.Client.Std.contract.UserAuth
                    {
                        UserId = eventUnit.UID,
                        UserType = 1
                    },
                    Parameters = parameters
                });
            }
            catch (Exception ex){
                try
                {
                    await parkExternCallRepo.InsertAsync(new ParkExternCall()
                    {
                        MallID = eventUnit.MallID,
                        Method = "EventHandle",
                        Request = "EventHandle",
                        IsSuccess = true,
                        CreateTime = DateTime.Now,
                        InterfaceType = "车场-EventHandle日志",
                        Keyword = "EventHandle",
                        Response = ex.Message,
                        StartTime = DateTime.Now.ToString("yyy-MM-dd HH:mm:ss"),
                        EndTime = DateTime.Now.ToString("yyy-MM-dd HH:mm:ss")
                    });
                }
                catch (Exception)
                {
                }
            }
        }
    }
}
