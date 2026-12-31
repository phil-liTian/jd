using Mc.Custom.MQ.Service.Util;
using MongoDB.Repository;
using Newtonsoft.Json;
using Raven.Message.RabbitMQ;
using Raven.Message.RabbitMQ.Configuration;
using Raven.Serializer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MQ.Service.Job
{
    public class ConsumeCardUpgradeJob : BaseMQSubscribeJobUseMallType
    {

        private static ConsumeCardUpgradeJob _instance;
        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="client"></param>
        public static new void Init()
        {
            _instance = new ConsumeCardUpgradeJob();
            Mc.Util.LocalLog.GetInstance.LogInfo(_instance.JobName + "-初始化");
        }
        /// <summary>
        /// 获取实例
        /// </summary>
        public static ConsumeCardUpgradeJob GetInstance
        {
            get
            {
                if (_instance == null)
                {
                    throw new Exception("ConsumeCardUpgradeJob.Init初始化方法");
                }
                return _instance;
            }
        }

        public ConsumeCardUpgradeJob()
        {
            string exChange = "event_exchange";
            string routeKey = "userconsume";
            string queue = "userconsume_cardupgrade_customer";
            string mqConfigName = "ConsumeCardUpgradeJob";
            string jobName = "用户消费订阅事件";
            string mallExConfigKey = "Custom_MQ_UserConsumeNotify_CardUpgrade";
            string connectionString = Config.MasterMQConnectionString;
            Init(exChange, routeKey, queue, mqConfigName, jobName, mallExConfigKey, connectionString);
        }


        protected override bool MessageReceived(string msg)
        {
            try
            {
                var requestData = JsonConvert.DeserializeObject<ClientApp.Service.ContractModel.MQConsumeModel>(msg);
                if (MallTypes.ContainsKey(requestData.MallID))
                {
                    var response = Mc.Custom.Client.APIClient.GetInstance.ConsumeCardUpgrade(requestData).GetAwaiter().GetResult();
#if DEBUG
                    if (response.Code != 1)
                    {
                        Mc.Util.LocalLog.GetInstance.LogInfo($"MallID:{requestData.MallID},UID:{requestData.UserID},{JobName},{response.Message}");
                    }
#endif
                }
                else
                {
                    //Mc.Util.LocalLog.GetInstance.LogInfo($"MallID:{requestData.MallID},UID:{requestData.UserID},{JobName},未配置订阅，忽略");
                }
            }
            catch (Exception ex)
            {
                Mc.Util.LocalLog.GetInstance.LogError(ex.Message, ex);
            }
            return true;
        }
    }
}
