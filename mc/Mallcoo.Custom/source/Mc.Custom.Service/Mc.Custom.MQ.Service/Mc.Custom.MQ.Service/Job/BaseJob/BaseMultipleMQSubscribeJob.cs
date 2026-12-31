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

namespace Mc.Custom.MQ.Service.Job
{
    /// <summary>
    /// 多个订阅队列
    /// 使用10000商场下的扩展配置
    /// </summary>
    public abstract class BaseMultipleMQSubscribeJob : IMQSubscribeJob
    {
        protected string ExChange;
        protected string RouteKey;
        protected string Queue;
        protected string MQConfigName;
        protected string ConnectionString;
        protected List<long> MallIDs = new List<long>();
        protected string ExConfigValue = "";
        /// <summary>
        /// 消息订阅配置MallID
        /// </summary>
        protected readonly long ExMallID = 10000;
        protected string MallExConfigKey;
        protected string JobName = "";
        public int SubscribeCount { get; set; } = 0;

        public virtual string GetJobName()
        {
            return JobName;
        }

        public void Init() { }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="exChange"></param>
        /// <param name="routeKey"></param>
        /// <param name="queue"></param>
        /// <param name="jobName"></param>
        public void Init(string exChange, string routeKey, string queue, string mqConfigName, string jobName, string mallExConfigKey, string connectionString)
        {
            ExChange = exChange;
            RouteKey = routeKey;
            Queue = queue;
            MQConfigName = mqConfigName;
            JobName = jobName;
            MallExConfigKey = mallExConfigKey;
            ConnectionString = connectionString;
        }


        public virtual async Task CheckUpdate()
        {
            var newConfig = await GetExConfig();
            //没有配置值的话
            if (string.IsNullOrWhiteSpace(newConfig))
            {
                //取消全部订阅
                foreach (var item in MallIDs)
                {
                    CancelSubscribe(item);
                }
                MallIDs.Clear();
            }
            else
            {
                if (newConfig != ExConfigValue)
                {
                    var newMallIDs = ConvertMallIDs(newConfig);
                    var _tuple = Tools.GetAddAndRemoveItems(MallIDs, newMallIDs);
                    var addList = _tuple.Item1;
                    var removeList = _tuple.Item2;

                    foreach (var item in addList)
                    {
                        MallIDs.Add(item);
                        Subscribe(ConnectionString, item);
                    }

                    foreach (var item in removeList)
                    {
                        MallIDs.Remove(item);
                        CancelSubscribe(item);
                    }
                }
            }
            ExConfigValue = newConfig;
        }

        protected virtual List<long> ConvertMallIDs(string configValue)
        {
            return configValue.Split(',').Select(o => long.Parse(o)).ToList();
        }

        public virtual async Task Start()
        {
            await CheckUpdate();
            //var newConfig = await GetExConfig();
            //if (!string.IsNullOrWhiteSpace(newConfig))
            //{
            //    MallIDs = ConvertMallIDs(newConfig);
            //    //全部订阅
            //    foreach (var item in MallIDs)
            //    {
            //        Subscribe(ConnectionString, item);
            //    }
            //    ExConfigValue = newConfig;
            //}
        }

        /// <summary>
        /// 收到消息时的处理
        /// </summary>
        /// <param name="msg">MallID|msg</param>
        /// <returns></returns>
        protected abstract bool MessageReceived(string msg);

        public virtual string BuildQueueName(long mallId)
        {
            return Queue.Replace("{mallid}", mallId.ToString());
        }
        public virtual string BuildRouteKey(long mallId)
        {
            return RouteKey.Replace("{mallid}", mallId.ToString());
        }
        public virtual string BuildMQConfigName(long mallId)
        {
            return $"{MQConfigName}_{mallId}";
        }
        public virtual string BuildJobName(long mallId)
        {
            return $"{JobName}({mallId})";
        }

        /// <summary>
        /// 订阅消息
        /// </summary>
        /// <param name="connectionString">消息订阅服务器</param>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public virtual bool Subscribe(string connectionString, long mallId = 0)
        {
            string routeKey = RouteKey;
            string queue = Queue;
            string configName = MQConfigName;
            string jobName = JobName;
            if (mallId != 0)
            {
                queue = BuildQueueName(mallId);
                routeKey = BuildRouteKey(mallId);
                configName = BuildMQConfigName(mallId);
                jobName = BuildJobName(mallId);
            }
            Mc.Util.LocalLog.GetInstance.LogInfo("订阅消息:" + jobName);
            //配置
            var RabbitClient = ClientFactory.Create(config: new ClientConfiguration
            {
                Uri = connectionString,
                Name = configName,
                SerializerType = SerializerType.NewtonsoftJson
            });
            //订阅
            var flag = RabbitClient.Subscribe<string>(queue, ExChange, routeKey, msg => MessageReceived(mallId + "|" + msg));
            if (flag)
            {
                SubscribeCount++;
            }
            else
            {
                Mc.Util.LocalLog.GetInstance.LogInfo(jobName + "-订阅失败");
            }
            return flag;
        }

        /// <summary>
        /// 取消订阅
        /// </summary>
        /// <param name="mallId"></param>
        public virtual void CancelSubscribe(long mallId = 0)
        {
            if (SubscribeCount > 0)
            {
                string configName;
                string jobName;
                if (mallId != 0)
                {
                    configName = BuildMQConfigName(mallId);
                    jobName = BuildJobName(mallId);

                    Mc.Util.LocalLog.GetInstance.LogInfo(jobName + "-取消订阅");
                    ClientFactory.DisposeClient(configName);
                    SubscribeCount--;
                }
                else
                {
                    foreach (var item in MallIDs)
                    {
                        configName = BuildMQConfigName(item);
                        jobName = BuildJobName(item);

                        Mc.Util.LocalLog.GetInstance.LogInfo(jobName + "-取消订阅");
                        ClientFactory.DisposeClient(configName);
                        SubscribeCount--;
                    }
                }
            }
        }

        /// <summary>
        /// 移除队列 - 只移除无消费者且为空的队列
        /// </summary>
        /// <param name="mallId"></param>
        public virtual void RemoveQueue(long mallId)
        {
            try
            {
                var _mqClient = new RabbitMQ.Client.ConnectionFactory()
                {
                    Uri = ConnectionString
                };
                var _mqConnect = _mqClient.CreateConnection();
                var channel = _mqConnect.CreateModel();
                string queueName = BuildQueueName(mallId);
                channel.QueueDelete(queueName, true, true);
                Mc.Util.LocalLog.GetInstance.LogInfo($"移除队列【{queueName}】");
                channel.Close();
                _mqConnect.Close();
            }
            catch (Exception ex)
            {
                Mc.Util.LocalLog.GetInstance.LogError("移除队列失败，" + ex.Message, ex);
            }
        }

        /// <summary>
        /// 获取商场扩展配置
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="exConfigKey"></param>
        /// <returns></returns>
        public async Task<string> GetExConfig(long mallId = 0, string exConfigKey = "")
        {
            if (mallId == 0)
            {
                mallId = ExMallID;
            }
            if (string.IsNullOrWhiteSpace(exConfigKey))
            {
                exConfigKey = MallExConfigKey;
            }
            return await MallExConfig.GetExConfig(mallId, exConfigKey);
        }

        public virtual void Stop()
        {
            CancelSubscribe();
        }
    }
}