using Mc.ClientUser.MQ;
using Mc.ClientUser.MQ.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Business.MQPublish
{
    /// <summary>
    /// SNS用户绑定事件
    /// </summary>
    public class ChangeUserSNSInfoPub
    {
        public static void Pub(MQUserSNSInfo mqUserSNSInfo)
        {
            try
            {
                MQClientTopic.Instance.mqClientTopic.Publish<string>(Newtonsoft.Json.JsonConvert.SerializeObject(mqUserSNSInfo), "usertopic.usersnsinfo." + mqUserSNSInfo.MallID, "usertopic");
            }
            catch { }
        }
    }
}
