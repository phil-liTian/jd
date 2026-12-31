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
    /// 用户绑定faceid
    /// </summary>
    public class BindUserFacePub
    {
        public static void Pub(MQBindUserFace mqBindUserFace)
        {
            MQClient.Instance.mqclient.Publish<string>(Newtonsoft.Json.JsonConvert.SerializeObject(mqBindUserFace), "face.binduserface", "face");
        }
    }
}
