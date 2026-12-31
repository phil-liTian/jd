using Newtonsoft.Json;
using Mc.Invite.MQ.Service.Util;
using Raven.Message.RabbitMQ;
using Raven.Message.RabbitMQ.Configuration;
using Raven.Serializer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RabbitMQ.Client;

namespace Mc.Invite.MQ.Service.Job
{
    /// <summary>
    /// 单个订阅队列
    /// 使用10000商场下的扩展配置
    /// </summary>
    public abstract class BaseMQSubscribeJob : IMQSubscribeJob
    {
        /// <summary>
        /// 交换机
        /// </summary>
        protected string ExChange;
        /// <summary>
        /// 路由
        /// </summary>
        protected string RouteKey;
        /// <summary>
        /// 队列名称
        /// </summary>
        protected string Queue;
        /// <summary>
        /// 配置名
        /// </summary>
        protected string MQConfigName;
        protected string ConnectionString;
        protected List<long> MallIDs;
        protected string ExConfigValue = "";
        /// <summary>
        /// 消息订阅配置MallID
        /// </summary>
        protected readonly long ExMallID = 10000;
        protected string MallExConfigKey;
        protected string JobName = "";


        public virtual void Init() { }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="exChange"></param>
        /// <param name="routeKey"></param>
        /// <param name="queue"></param>
        /// <param name="jobName"></param>
        public virtual void Init(string exChange, string routeKey, string queue, string mqConfigName, string jobName, string mallExConfigKey, string connectionString)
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
                //为了保证队列正常处理，不应取消订阅，避免由服务器保持的队列出现内容积压
                ////取消订阅
                //CancelSubscribe();
                MallIDs = new List<long>();
                ExConfigValue = newConfig;
            }
            else
            {
                if (newConfig != ExConfigValue)
                {
                    MallIDs = ConvertMallIDs(newConfig);
                    ExConfigValue = newConfig;
                }
            }
        }

        protected virtual List<long> ConvertMallIDs(string configValue)
        {
            return configValue.Split(',').Select(o => long.Parse(o)).ToList();
        }

        public virtual async Task Start()
        {
            await CheckUpdate();
            Subscribe(ConnectionString);
        }

        /// <summary>
        /// 收到消息时的处理
        /// </summary>
        /// <param name="msg">MallID|msg</param>
        /// <returns></returns>
        protected abstract bool MessageReceived(string msg);

        /// <summary>
        /// 订阅消息
        /// </summary>
        /// <param name="connectionString">消息订阅服务器</param>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public virtual bool Subscribe(string connectionString)
        {
            Mc.Util.LocalLog.GetInstance.LogInfo("订阅消息:" + JobName);
            try
            {
                var config = new ClientConfiguration
                {
                    Uri = connectionString,
                    Name = MQConfigName,
                    SerializerType = SerializerType.NewtonsoftJson
                };
                //配置
                var RabbitClient = ClientFactory.Create(config: config);
                //订阅
                var flag = RabbitClient.Subscribe<string>(Queue, ExChange, RouteKey, msg => MessageReceived(msg));
                if (flag == false)
                {
                    Mc.Util.LocalLog.GetInstance.LogInfo(JobName + "-订阅失败");
                }
                return flag;
            }
            catch (Exception ex)
            {
                Mc.Util.LocalLog.GetInstance.LogInfo(JobName + "-订阅失败");
                Mc.Util.LocalLog.GetInstance.LogError(JobName + "-订阅失败," + ex.Message, ex);
            }
            return false;
        }

        /// <summary>
        /// 取消订阅
        /// </summary>
        /// <param name="mallId"></param>
        public void CancelSubscribe()
        {
            Mc.Util.LocalLog.GetInstance.LogInfo(JobName + "-取消订阅");
            ClientFactory.DisposeClient(MQConfigName);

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

        /// <summary>
        /// (未实现)记录错误日志 - 方便查询
        /// </summary>
        protected virtual void LogError(long mallId, string type, string mqMsg, ClientApp.Service.ContractModel.ResponseModel response = null, Exception ex = null)
        {
            
        }
    }

}