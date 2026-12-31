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
    /// 微信关注事件
    /// </summary>
    public class WXSubscribePub
    {
        public static void Pub(MQWXSubscribe mqWXSub)
        {
            try
            {
                MQClient.Instance.mqclient.Publish<string>(Newtonsoft.Json.JsonConvert.SerializeObject(mqWXSub), "user.wxsubscribe", "user");
            }
            catch { }
        }
    }
}
