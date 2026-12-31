using Newtonsoft.Json;
using Mc.Custom.MQ.Service.Util;
using Raven.Message.RabbitMQ;
using Raven.Message.RabbitMQ.Configuration;
using Raven.Serializer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net;
using System.IO;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace Mc.Custom.MQ.Service.Job
{
    /// <summary>
    /// 测试队列地址：amqp://guest:1234qwer@121.40.119.230:5672
    /// 正式：amqp://guest:1234qwer@production.publish-subscribe.rabbitmq:5672
    /// </summary>
    public class MarketingRulesJob : BaseMQSubscribeJobUseMallType
    {
        private static MarketingRulesJob _instance;
        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="client"></param>
        public static new void Init()
        {
            _instance = new MarketingRulesJob();
            Mc.Util.LocalLog.GetInstance.LogInfo(_instance.JobName + "-初始化");

            //子任务
            MarketingRulesChildJob.InitAndStart();
        }
        /// <summary>
        /// 获取实例
        /// </summary>
        public static MarketingRulesJob GetInstance
        {
            get
            {
                if (_instance == null)
                {
                    throw new Exception("请先执行MarketingRulesJob.Init初始化方法");
                }
                return _instance;
            }
        }

        public MarketingRulesJob()
        {
            string exChange = "RuleEngine";
            string routeKey = "RuleEngine.Sence";
            string queue = "Rules_Marketing_Custom";
            string mqConfigName = "MarketingRulesJob";
            string jobName = "IMS自动化规则引擎触发";
            string mallExConfigKey = "Custom_MQ_MarketingRule";
            string connectionString = Config.MasterMQConnectionString;
            Init(exChange, routeKey, queue, mqConfigName, jobName, mallExConfigKey, connectionString);
        }

        protected override bool MessageReceived(string msg)
        {
#if DEBUG
            Mc.Util.LocalLog.GetInstance.LogInfo(msg);
#endif
            try
            {
                var requestData = JsonConvert.DeserializeObject<ClientApp.Service.ContractModel.MQ.MQMarketingRuleActiveModel>(msg);
                if (MallTypes.ContainsKey(requestData.MallID))
                {
                    foreach (var item in MallTypes[requestData.MallID])
                    {
                        MarketingRulesChildJob.AddTask(new ClientApp.Service.ContractModel.MQ.MQMarketingRuleActiveRequest() { MallType = item, Data = requestData });
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                Mc.Util.LocalLog.GetInstance.LogError(ex.Message, ex);
            }
            return true;
        }

        public async Task SendRequest(ClientApp.Service.ContractModel.MQ.MQMarketingRuleActiveRequest request)
        {
            try
            {
                await Mc.Custom.Client.APIClient.GetInstance.MQMarketingRuleActive(request);
            }
            catch (Exception ex)
            {
                Mc.Util.LocalLog.GetInstance.LogError(ex.Message, ex);
            }
#if DEBUG

            Mc.Util.LocalLog.GetInstance.LogInfo($"MallID:{request.Data.MallID},UID:{request.Data.UserID},{JobName}, 正确处理");
#endif
        }

        public override void Stop()
        {
            base.Stop();
            //结束子任务
            MarketingRulesChildJob.Stop();
        }

    }
}
