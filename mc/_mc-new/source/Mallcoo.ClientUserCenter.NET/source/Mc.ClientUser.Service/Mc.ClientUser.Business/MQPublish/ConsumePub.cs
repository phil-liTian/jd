using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Business.MQPublish
{
    /// <summary>
    /// 消费事件
    /// </summary>
    public class ConsumePub
    {
        public static void Pub(ClientUser.MQ.Model.MQConsume mqconsume)
        {
            try
            {
                Mc.ClientUser.MQ.MQClient.Instance.mqclient.Publish<string>(Newtonsoft.Json.JsonConvert.SerializeObject(mqconsume), "userconsume", "event_exchange");
            }
            catch (Exception ex)
            {

            }
        }
    }
}
