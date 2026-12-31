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
    /// 签到事件
    /// </summary>
    public class CheckInPub
    {
        public static void Pub(MQCheckin mqCheckin)
        {
            try
            {
                MQClientTopic.Instance.mqClientTopic.Publish<string>(Newtonsoft.Json.JsonConvert.SerializeObject(mqCheckin), "usertopic.checkin." + mqCheckin.MallID, "usertopic");
            }
            catch { }
        }
        
    }
}
