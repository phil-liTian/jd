using Mc.ClientUser.MQ.Model.PubModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Business.MQPublish
{
    /// <summary>
    ///LightUID绑定UID事件
    /// </summary>
    public class LightUserPub
    {
        public static void Pub(MQLightUserMerge mqLightUserMerge)
        {
            try
            {
                MQ.MQClientTopic.Instance.mqClientTopic.Publish<string>(Newtonsoft.Json.JsonConvert.SerializeObject(mqLightUserMerge), "usertopic.lightuser." + mqLightUserMerge.MallID, "usertopic");
            }
            catch { }
        }
    }
}
