using Mc.ClientUser.MQ.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Business.MQPublish
{
    /// <summary>
    /// 积分作废事件
    /// </summary>
    public class BonusInvalidPub
    {
        public static void Pub(MQBonusInvalid mqBonusInvalid)
        {
            try
            {
                MQ.MQClientTopic.Instance.mqClientTopic.Publish<string>(Newtonsoft.Json.JsonConvert.SerializeObject(mqBonusInvalid), "usertopic.bonusinvalid." + mqBonusInvalid.MallID, "usertopic");
            }
            catch { }
        }
    }
}
