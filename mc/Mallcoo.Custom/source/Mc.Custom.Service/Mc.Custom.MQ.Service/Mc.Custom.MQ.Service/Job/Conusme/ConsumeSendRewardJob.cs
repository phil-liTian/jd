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
   public static class ConsumeSendRewardJob
    {
        static readonly string ExChange = "event_exchange";
        static readonly string Queue = "userconsume_customer";
        static readonly string RouteKey = "userconsume";
        public static async Task ExecuteAsync()
        {
            await Task.Run(() =>
            {
                foreach (var mallID in Config.ConsumeRewardMallIDs)
                {
                    Subscribe();
                }
            });
        }
        public static void Start()
        {
            foreach (var mallID in Config.ConsumeRewardMallIDs)
            {
                Subscribe();
            }
        }
        public static bool Subscribe()
        {
            Mc.Util.LocalLog.GetInstance.LogInfo("订阅消息:消费送奖励");

            //配置
            var RabbitClient = ClientFactory.Create(config: new ClientConfiguration
            {
                Uri = Config.MasterMQConnectionString,
                Name = "ConsumeSendRewardJob",
                SerializerType = SerializerType.NewtonsoftJson
            }, log: new MyLog());
            //订阅
            var flag = RabbitClient.Subscribe<string>(Queue, ExChange, RouteKey, msg => {
                return MessageReceived(msg).GetAwaiter().GetResult();
            });
            if (!flag)
            {
                Mc.Util.LocalLog.GetInstance.LogInfo("消费送奖励-订阅失败");
            }
            return true;
        }

        private static async Task<bool> MessageReceived(string msg)
        {
            try
            {
                var requestData = JsonConvert.DeserializeObject<ClientApp.Service.ContractModel.MQConsumeModel>(msg);
                if (Config.ConsumeRewardMallIDs.Contains(requestData.MallID))
                {
                    await Mc.Custom.Client.APIClient.GetInstance.MQUserConsume(requestData);
                }
                else
                {
                    //Mc.Util.LocalLog.GetInstance.LogInfo($"MallID:{requestData.MallID},UID:{requestData.UserID},未配置消费送奖励，忽略");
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
