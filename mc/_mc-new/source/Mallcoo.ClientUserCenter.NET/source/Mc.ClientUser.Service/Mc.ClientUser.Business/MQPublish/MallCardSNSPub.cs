using Mc.ClientUser.MQ;
using Mc.ClientUser.MQ.Model.PubModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Business.MQPublish
{
    public class MallCardSNSPub
    {
        public static void Pub(MQMallCardSNS mqMallCardCS)
        {
            try
            {
                MQClientTopic.Instance.mqClientTopic.Publish<string>(Newtonsoft.Json.JsonConvert.SerializeObject(mqMallCardCS), "usertopic.mallcardsns." + mqMallCardCS.MallID, "usertopic");
            }
            catch { }
        }
    }
}
