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
    /// 拍照单据上传事件
    /// </summary>
    public class PosTicketUpPub
    {
        public static void Pub(MQPosTicketBonus mqPerfectUserInfo)
        {
            try
            {
                MQClient.Instance.mqclient.Publish<string>(Newtonsoft.Json.JsonConvert.SerializeObject(mqPerfectUserInfo), "user.posticketbonus", "user");
            }
            catch { }
        }
    }
}
