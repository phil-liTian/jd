using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Custom.MQ.Service.Util;
using Mc.Custom.MQ.Service.Job.Event.Dto;
using Mc.Custom.Entity.Event;
using Raven.Message.RabbitMQ.Configuration;
using Mc.Custom.MP.Repository.Base;

namespace Mc.Custom.MQ.Service.Job.Event
{
    public class AutoSubscrilbeJob : SubBaseMQSubscribeJob
    {
        static LBaseRepository<AutoEventConfig> autoEventConfigRepository => MongoDB.Repository.RepositoryContainer.Resolve<LBaseRepository<AutoEventConfig>>();
        public static AutoSubscrilbeJob CreaceJob(AutoEventConfig config)
        {
            var _instance = new AutoSubscrilbeJob();
            _instance.Init(config);
            return _instance;
        }
        private AutoEventConfig eventConfig;
        private List<long> execMallids = new List<long>();


        public string getEventId()
        {
            return MQConfigName;
        }

        public AutoSubscrilbeJob Init(AutoEventConfig config)
        {
            eventConfig = config;
            if (eventConfig == null)
            {
                var ex = new Exception("配置错误");
                Mc.Util.LocalLog.GetInstance.LogError(JobName + "-初始化", ex);
                throw ex;
            }
            exchangeType = config.exchangeType;
            var connString = Config.MasterMQConnectionString;
            if (!string.IsNullOrEmpty(eventConfig.MQConnectionStr))
            {
                connString = eventConfig.MQConnectionStr;
            }
            Init(eventConfig.ExChangeName, eventConfig.RouteKey, eventConfig.QueueName, eventConfig.GroupId+ eventConfig.EventId, eventConfig.EventName, eventConfig.MallExConfigKey, connString);
            Mc.Util.LocalLog.GetInstance.LogInfo(JobName + "-初始化");
            this.execMallids = config.execMallids??new List<long>();
            return this;
        }

        protected override bool MessageReceived(string msg)
        {
            Console.WriteLine($"来自{eventConfig.EventName}的消息{msg}");
            try
            {
                IMallIdMsg mallIdMsg = Newtonsoft.Json.JsonConvert.DeserializeObject<IMallIdMsg>(msg);
                if (mallIdMsg.MallId > 0 && execMallids.Count > 0 && !execMallids.Contains(mallIdMsg.MallId))
                {
                    return true;
                }
            }
            catch(Exception ex)
            {
                Mc.Custom.Client.APIClient.GetInstance.AddExceptionLog(new ClientApp.Service.ContractModel.Logs.ExceptionLogRequest()
                {
                    Type = 0,
                    Exception = ex.getErrorMsg() + $"\n-----------------------------------------------------------------------------\n{eventConfig.Url}\n{msg}",
                    StackTrace = ex.StackTrace,
                    TypeName = "MQ自动服务反序列化异常"
                });
                return true;
            }
    
            dynamic request = Newtonsoft.Json.JsonConvert.DeserializeObject<dynamic>(msg);
            if (eventConfig.ExtendConfig != null && eventConfig.ExtendConfig.Count() > 0)
            {
                foreach (var item in eventConfig.ExtendConfig)
                {
                    request[item.Key] = item.Value;
                }
            }
            try
            {
                var response = Mc.Custom.HttpClient.APIClientV3.GetInstance(eventConfig.Url).DoPost<object, object>(request).GetAwaiter().GetResult();

            }
            catch (Exception ex)
            {
                Mc.Custom.Client.APIClient.GetInstance.AddExceptionLog(new ClientApp.Service.ContractModel.Logs.ExceptionLogRequest()
                {
                    Type = 0,
                    Exception = ex.getErrorMsg()+$"\n-----------------------------------------------------------------------------\n{eventConfig.Url}\n{msg}",
                    StackTrace = ex.StackTrace,
                    TypeName = "MQ自动服务请求异常"
                });
                return false;
            }
            //            if (MallTypes.ContainsKey(request.Mallid.Value))
            //            {
            //                foreach (var MallType in MallTypes[request.Mallid.Value])
            //                {
            //                    request.MallType = MallType;


            //                    //var response = Mc.Custom.Client.APIClient.GetInstance.ConsumeBonus(request).GetAwaiter().GetResult();
            //#if DEBUG
            //                    //if (response.Code != 1)
            //                    //{
            //                    //    Mc.Util.LocalLog.GetInstance.LogInfo(Newtonsoft.Json.JsonConvert.SerializeObject(request));
            //                    //}
            //#endif
            //                }
            //            }



            return true;
        }

        public override Task Start()
        {
            return base.Start();
        }

        public override void CancelSubscribe()
        {
            base.CancelSubscribe();
        }
        public override async Task CheckUpdate()
        {
            eventConfig = await autoEventConfigRepository.GetAsync(x => x.ID == eventConfig.ID);
        }
        protected override bool SubscribeMQ(ClientConfiguration config)
        {
            try
            {
                return base.SubscribeMQ(config);
            }
            catch (Exception ex)
            {
                Mc.Custom.Client.APIClient.GetInstance.AddExceptionLog(new ClientApp.Service.ContractModel.Logs.ExceptionLogRequest()
                {
                    Type = 0,
                    Exception = ex.getErrorMsg()+Newtonsoft.Json.JsonConvert.SerializeObject(config),
                    StackTrace = ex.StackTrace,
                    TypeName = "自动服务订阅异常"
                });

                throw ex;
            }
        }
    }
}
