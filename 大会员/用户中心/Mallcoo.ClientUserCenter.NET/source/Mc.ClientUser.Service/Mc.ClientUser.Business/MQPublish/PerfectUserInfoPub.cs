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
    /// 完善用户资料事件
    /// </summary>
    public class PerfectUserInfoPub
    {
        public static void Pub(MQPerfectUserInfo mqPerfectUserInfo)
        {
            try
            {
                MQClient.Instance.mqclient.Publish<string>(Newtonsoft.Json.JsonConvert.SerializeObject(mqPerfectUserInfo), "user.userinfo", "user");
            }
            catch { }
        }
    }
}
