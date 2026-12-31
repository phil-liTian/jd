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
    /// 积分超上限事件
    /// </summary>
    public class BonusLimitPub
    {

        public static void Pub(MQBonusLimit mqBonusLimit)
        {
            try
            {
                MQClientTopic.Instance.mqClientTopic.Publish<string>(Newtonsoft.Json.JsonConvert.SerializeObject(mqBonusLimit), "usertopic.bonuslimit." + mqBonusLimit.MallID, "usertopic");
            }
            catch { }
        }
    }
}
