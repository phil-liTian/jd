using Mc.ClientUser.MQ;
using Mc.ClientUser.MQ.Model;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Util;
using MongoDB.Bson;
using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Business.MQPublish
{
    /// <summary>
    /// 用户冻结解冻发布订阅
    /// </summary>
    public class UserChangeStatusPub
    {
        public static void Pub(MQUserChangeStatus mqUserCS)
        {
            try
            {
                MQClientTopic.Instance.mqClientTopic.Publish<string>(Newtonsoft.Json.JsonConvert.SerializeObject(mqUserCS), "usertopic.userchangestatus." + mqUserCS.MallID, "usertopic");
            }
            catch { }
        }
    }
}
