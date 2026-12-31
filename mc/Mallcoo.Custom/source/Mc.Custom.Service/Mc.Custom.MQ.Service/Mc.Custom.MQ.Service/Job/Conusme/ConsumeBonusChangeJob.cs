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
    public class ConsumeBonusChangeJob : BaseMQSubscribeJobUseMallType
    {

        private static ConsumeBonusChangeJob _instance;
        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="client"></param>
        public static new void Init()
        {
            _instance = new ConsumeBonusChangeJob();
            Mc.Util.LocalLog.GetInstance.LogInfo(_instance.JobName + "-初始化");
        }
        /// <summary>
        /// 获取实例
        /// </summary>
        public static ConsumeBonusChangeJob GetInstance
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

        public ConsumeBonusChangeJob()
        {
            string exChange = "user";
            string routeKey = "user.consumebonus";
            string queue = "consumebonus_special_customer";
            string mqConfigName = "ConsumeBonusChangeJob";
            string jobName = "消费积分订阅事件";
            string mallExConfigKey = "Custom_MQ_ConsumeBonusChange_Special";
            string connectionString = Config.MasterMQConnectionString;
            Init(exChange, routeKey, queue, mqConfigName, jobName, mallExConfigKey, connectionString);
        }

        protected override bool MessageReceived(string msg)
        {
            try
            {
                var requestData = JsonConvert.DeserializeObject<ClientApp.Service.ContractModel.SubMQConsumeBonus>(msg);
                if (MallTypes.ContainsKey(requestData.MallID))
                {
                    foreach(var MallType in MallTypes[requestData.MallID])
                    {
                        requestData.MallType = MallType;
                        var response = Mc.Custom.Client.APIClient.GetInstance.ConsumeBonus(requestData).GetAwaiter().GetResult();
#if DEBUG
                        if (response.Code != 1)
                        {
                            Mc.Util.LocalLog.GetInstance.LogInfo($"MallID:{requestData.MallID},UID:{requestData.UserID},{JobName},{response.Message}");
                        }
#endif
                    }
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
