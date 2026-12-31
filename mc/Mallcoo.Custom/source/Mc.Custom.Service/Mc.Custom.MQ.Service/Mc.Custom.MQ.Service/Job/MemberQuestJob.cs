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
    public class MemberQuestJob : BaseMQSubscribeJob
    {
        private static MemberQuestJob _instance;
        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="client"></param>
        public static new void Init()
        {
            _instance = new MemberQuestJob();
            Mc.Util.LocalLog.GetInstance.LogInfo(_instance.JobName + "-初始化");
        }
        /// <summary>
        /// 获取实例
        /// </summary>
        public static MemberQuestJob GetInstance
        {
            get
            {
                if (_instance == null)
                {
                    throw new Exception("请先执行MemberQuestJob.Init初始化方法");
                }
                return _instance;
            }
        }

        public MemberQuestJob()
        {
            string exChange = "BIEX_MarketingTask";
            string routeKey = "task";
            string queue = "BIQ_MarketingForTask";
            string mqConfigName = "MemberQuestJob";
            string jobName = "会员任务";
            string mallExConfigKey = "Custom_MQ_MemberQuestMallIDs";
            string connectionString = Config.MemberQuestAndInviteConnectionString;
            Init(exChange, routeKey, queue, mqConfigName, jobName, mallExConfigKey, connectionString);
        }

        protected override bool MessageReceived(string msg)
        {
            Mc.Util.LocalLog.GetInstance.LogInfo(msg);
            try
            {
                var requestData = JsonConvert.DeserializeObject<List<ClientApp.Service.ContractModel.MemberQuest.MemberQuestClearRequest>>(msg);
                foreach (var item in requestData)
                {
                    if (MallIDs.Contains(item.MallID))
                    {
                        var result = Mc.Custom.Client.APIClient.GetInstance.MemberQuestClear(item).Result;
                    }
                    else
                    {
                        //Mc.Util.LocalLog.GetInstance.LogInfo($"MallID:{item.MallID},UID:{item.UserID},{JobName},未配置会员任务订阅，忽略");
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

    }
}
