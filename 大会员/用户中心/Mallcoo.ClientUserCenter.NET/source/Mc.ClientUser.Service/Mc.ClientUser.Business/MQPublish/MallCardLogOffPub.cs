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
    /// 会员注销事件
    /// </summary>
    public class MallCardLogOffPub
    {
        public static void Pub(MQMallCardLogOff mqMallCardLO)
        {
            try
            {
                MQClientTopic.Instance.mqClientTopic.Publish<string>(Newtonsoft.Json.JsonConvert.SerializeObject(mqMallCardLO), "usertopic.mallcardlogoff." + mqMallCardLO.MallID, "usertopic");
            }
            catch { }
        }
    }
}
