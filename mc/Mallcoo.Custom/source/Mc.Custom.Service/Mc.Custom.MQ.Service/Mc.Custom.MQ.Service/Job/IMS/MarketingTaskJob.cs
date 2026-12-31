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
    public class MarketingTaskJob : BaseMQSubscribeJobUseMallType
    {
        private static MarketingTaskJob _instance;
        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="client"></param>
        public static new void Init()
        {
            _instance = new MarketingTaskJob();
            Mc.Util.LocalLog.GetInstance.LogInfo(_instance.JobName + "-初始化");

            //子任务
            MarketingTaskChildJob.InitAndStart();
        }
        /// <summary>
        /// 获取实例
        /// </summary>
        public static MarketingTaskJob GetInstance
        {
            get
            {
                if (_instance == null)
                {
                    throw new Exception("请先执行MarketingTaskJob.Init初始化方法");
                }
                return _instance;
            }
        }

        public MarketingTaskJob()
        {
            string exChange = "BIEX_MarketingTask";
            string routeKey = "task";
            string queue = "BIQ_MarketingForTask";
            string mqConfigName = "MarketingTaskJob";
            string jobName = "IMS营销计划触发";
            string mallExConfigKey = "Custom_MQ_MarketingTask";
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
                var requestData = JsonConvert.DeserializeObject<List<ClientApp.Service.ContractModel.MQ.MarketingTaskRequestModel>>(msg);
                for (int i = 0; i < requestData.Count; i++)
                {
                    if (MallTypes.ContainsKey(requestData[i].MallID))
                    {
                        foreach (var item in MallTypes[requestData[i].MallID])
                        {
                            MarketingTaskChildJob.AddTask(new ClientApp.Service.ContractModel.MQ.MQMarketingTaskRequest() { MallType = item, Data = requestData[i] });
                        }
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

        public async Task SendRequest(ClientApp.Service.ContractModel.MQ.MQMarketingTaskRequest request)
        {
            try
            {
                await Mc.Custom.Client.APIClient.GetInstance.MQMarketingTask(request);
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
            MarketingTaskChildJob.Stop();
        }

    }
}
