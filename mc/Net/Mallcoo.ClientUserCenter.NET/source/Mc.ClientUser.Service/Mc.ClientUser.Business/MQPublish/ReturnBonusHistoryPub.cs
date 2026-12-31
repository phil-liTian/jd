using Mc.ClientUser.MQ.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Business.MQPublish
{
    /// <summary>
    /// 退货退积分事件
    /// </summary>
    public class ReturnBonusHistoryPub
    {
        public static void Pub(MQReturnBonusHistory mqReturnBonusHistory)
        {
            try
            {
                MQ.MQClientTopic.Instance.mqClientTopic.Publish<string>(Newtonsoft.Json.JsonConvert.SerializeObject(mqReturnBonusHistory), "usertopic.returnbonushistory." + mqReturnBonusHistory.MallID, "usertopic");
            }
            catch { }
        }
    }
}
