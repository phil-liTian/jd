using Mc.Custom.ClientApp.Service.ContractModel.XMJZ;
using Mc.Custom.MQ.Service.Util;
using Newtonsoft.Json;
using RabbitMQ.Client;
using Raven.Message.RabbitMQ.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MQ.Service.Job
{
    public class ConsumeUsertopicJob : BaseMQTopicSubscribeJobSingle
    {
        private static ConsumeUsertopicJob _instance;
        public static ConsumeUsertopicJob Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new ConsumeUsertopicJob();
                    Mc.Util.LocalLog.GetInstance.LogInfo(_instance.JobName + "-初始化");
                }
                return _instance;
            }
        }

        public ConsumeUsertopicJob()
        {
            Init("usertopic", "usertopic.bonuslimit.*", "PQR.Usertopic.Custom", "ConsumeUsertopicJob_MQ", "会员积分上限冻结会员", "Custom_MQ_Usertopic_mallIds", Config.MasterMQConnectionString);
        }

        protected override bool MessageReceived(string msg)
        {
            MQBonusLimitRequestSub request = JsonConvert.DeserializeObject<MQBonusLimitRequestSub>(msg);
            if (MallTypes.ContainsKey(request.MallID))
            {
                foreach (var item in MallTypes[request.MallID])
                {
                    try
                    {
                        request.MallType = item;
                        var response = Client.APIClient.GetInstance.MQXMJZFreezeMembers(request).ConfigureAwait(false).GetAwaiter().GetResult();
                    }
                    catch (Exception ex)
                    {
                        Mc.Util.LocalLog.GetInstance.LogError(ex.Message, ex);
                    }
                }
            }
            return true;
        }
    }
    public class MQBonusLimitRequestSub : MQBonusLimitRequest
    {
        /// <summary>
        /// MallType
        /// </summary>
        public string MallType { get; set; }
    }
}
