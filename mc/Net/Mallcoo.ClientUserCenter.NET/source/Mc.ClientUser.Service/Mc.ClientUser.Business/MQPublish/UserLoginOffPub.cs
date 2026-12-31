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
    /// 用户注销事件
    /// </summary>
    public class UserLoginOffPub
    {
        public static void Pub(MQUserLoginOff mqUserLoginOff)
        {
            try
            {
                MQClientTopic.Instance.mqClientTopic.Publish<string>(Newtonsoft.Json.JsonConvert.SerializeObject(mqUserLoginOff), "usertopic.userloginoff." + mqUserLoginOff.MallID, "usertopic");
            }
            catch { }
        }
    }
}
