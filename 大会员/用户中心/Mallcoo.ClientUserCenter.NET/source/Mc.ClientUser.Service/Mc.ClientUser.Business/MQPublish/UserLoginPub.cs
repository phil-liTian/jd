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
    /// 用户登录事件
    /// </summary>
    public class UserLoginPub
    {
        public static void Pub(MQUserLogin mqUserLogin)
        {
            try
            {
                MQClientTopic.Instance.mqClientTopic.Publish<string>(Newtonsoft.Json.JsonConvert.SerializeObject(mqUserLogin), "usertopic.userlogin." + mqUserLogin.MallID, "usertopic");
            }
            catch { }
        }
    }
}
