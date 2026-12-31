using Mc.ClientUser.MQ.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Business.MQPublish
{
    /// <summary>
    /// 积分处理结果事件
    /// </summary>
    public class BonusHandlerPub
    {
        
        public static void Pub(MQBonusHandleResult mqBonusHandleResult)
        {
            try
            {
                MQ.MQClientTopic.Instance.mqClientTopic.Publish<string>(Newtonsoft.Json.JsonConvert.SerializeObject(mqBonusHandleResult), "usertopic.bonushandleresult." + mqBonusHandleResult.MallID, "usertopic");
            }
            catch { }
        }
    }
}
