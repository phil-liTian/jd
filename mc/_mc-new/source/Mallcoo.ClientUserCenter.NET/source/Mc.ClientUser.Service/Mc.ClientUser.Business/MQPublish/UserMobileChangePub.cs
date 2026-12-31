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
    /// 用户手机修改事件
    /// </summary>
    public class UserMobileChangePub
    {
        public static void Pub(MQUserMobileChange mqMobileChange)
        {
            try
            {
                MQClientTopic.Instance.mqClientTopic.Publish<string>(Newtonsoft.Json.JsonConvert.SerializeObject(mqMobileChange), "usertopic.usermobilechange." + mqMobileChange.MallID, "usertopic");
            }
            catch { }
        }
    }
}
