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
    /// 会员状态变更事件
    /// </summary>
    public class MallCardStatusPub
    {
        public static void Pub(MQMallCardChangeStatus mqMallCardCS)
        {
            try
            {
                MQClientTopic.Instance.mqClientTopic.Publish<string>(Newtonsoft.Json.JsonConvert.SerializeObject(mqMallCardCS), "usertopic.mallcardchangestatus." + mqMallCardCS.MallID, "usertopic");
            }
            catch { }
        }
    }
}
