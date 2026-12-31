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
using RabbitMQ.Client;
using Mc.Custom.MQ.Service.Models;
using Newtonsoft.Json.Linq;
using Mc.Custom.ClientApp.Service.ContractModel.MQ;

namespace Mc.Custom.MQ.Service.Job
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
        /// <summary>
        /// 上次获取的配置值
        /// </summary>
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
                //取消订阅
                CancelSubscribe();
                MallIDs.Clear();
            }
            else
            {
                if (newConfig != ExConfigValue)
                {
                    MallIDs = ConvertMallIDs(newConfig);
                }
                //配置处理完成后再订阅
                if (string.IsNullOrWhiteSpace(ExConfigValue))
                {
                    //重新订阅
                    Subscribe(ConnectionString);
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
            //Subscribe(ConnectionString);
        }

        /// <summary>
        /// 收到消息时的处理 - 应抛出异常，父类带有异常处理并计入错误表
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
                var flag = RabbitClient.Subscribe<string>(Queue, ExChange, RouteKey, msg => MessageReceivedFunc(msg));
                if (flag)
                {
                    SubscribeCount++;
                }
                else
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
        /// 接收消息 - 带异常处理
        /// </summary>
        /// <param name="msg"></param>
        /// <returns></returns>
        protected virtual bool MessageReceivedFunc(string msg)
        {
#if DEBUG
            Mc.Util.LocalLog.GetInstance.LogDebug($"{JobName} | {msg}");
#endif
            bool flag;
            try
            {
                flag = MessageReceived(msg);
            }
            catch (Exception ex)
            {
                //防止消息积压，确认掉并计入错误表
                flag = true;
                var basic = GetBasicMQMessageModel(msg);
                LogError(basic.GetMallId(), basic.GetUserId(), "", msg, null, ex);
            }
            return flag;
        }

        /// <summary>
        /// 取消订阅
        /// </summary>
        /// <param name="mallId"></param>
        public virtual void CancelSubscribe()
        {
            if (SubscribeCount > 0)
            {
                Mc.Util.LocalLog.GetInstance.LogInfo(JobName + "-取消订阅");
                ClientFactory.DisposeClient(MQConfigName);
                SubscribeCount--;
            }
        }

        /// <summary>
        /// 移除队列
        /// </summary>
        /// <param name="mallId"></param>
        public virtual void RemoveQueue(long mallId = 0)
        {
            try
            {
                var _mqClient = new RabbitMQ.Client.ConnectionFactory()
                {
                    Uri = ConnectionString
                };
                var _mqConnect = _mqClient.CreateConnection();
                var channel = _mqConnect.CreateModel();
                string queueName = Queue;
                channel.QueueDelete(queueName, true, true);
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

        /// <summary>
        /// 记录错误日志
        /// </summary>
        protected virtual void LogError(long mallId, long uid, string type, string mqMsg, ClientApp.Service.ContractModel.ResponseModel response = null, Exception ex = null)
        {
            try
            {
                var err = new Entity.MQ.CustomMQErrorLog()
                {
                    MallID = mallId,
                    UID = uid,
                    Type = type,
                    MQMessage = mqMsg,
                    QueueName = Queue,
                };
                if (response != null)
                {
                    err.Code = response.Code;
                    err.ErrorMessage = response.Message;
                }
                if (ex != null)
                {
                    err.ErrorMessage = $"{ex.Message} , {ex.StackTrace}";
                }
                Custom.MP.Business.MQ.CustomMQErrorLogBusiness.Log(err).GetAwaiter().GetResult();
            }
            catch (Exception ex2)
            {
                Mc.Util.LocalLog.GetInstance.LogError(ex2.Message, ex2);
            }
            if (ex != null)
            {
                Mc.Util.LocalLog.GetInstance.LogError(ex.Message, ex);
            }
        }

        protected virtual BasicMQMessageModel GetBasicMQMessageModel(string message)
        {
            var res = new BasicMQMessageModel();
            if (!string.IsNullOrWhiteSpace(message))
            {
                try
                {
                    message = message.ToLower();
                    var entity = JsonConvert.DeserializeObject<JToken>(message);
                    foreach (var item in BasicMQMessageModel.MallIdElementNames)
                    {
                        long _t = entity.Value<long>(item);
                        if (_t > 0)
                        {
                            res.MallId = _t;
                            break;
                        }
                    }
                    foreach (var item in BasicMQMessageModel.UserIdElementNames)
                    {
                        long _t = entity.Value<long>(item);
                        if (_t > 0)
                        {
                            res.UserId = _t;
                            break;
                        }
                    }
                }
                catch
                {
                    //不处理
                }
            }
            return res;
        }
    }

    /// <summary>
    /// 带处理类型的单个订阅队列
    /// </summary>
    public abstract class BaseMQSubscribeJobUseMallType : BaseMQSubscribeJob
    {
        protected Dictionary<long, List<string>> MallTypes = new Dictionary<long, List<string>>();
        public override async Task CheckUpdate()
        {
            var newConfig = await GetExConfig();
            //没有配置值的话
            if (string.IsNullOrWhiteSpace(newConfig))
            {
                //取消订阅
                CancelSubscribe();
                //MallIDs = new List<long>();
                MallTypes.Clear();
            }
            else
            {
                if (newConfig != ExConfigValue)
                {
                    //MallIDs = ConvertMallIDs(newConfig);
                    ///{"xtd":[10763,10764],"bjjrj":[10179]}
                    var _newMallType = new Dictionary<long, List<string>>();
                    var _typeMallIDs = JsonConvert.DeserializeObject<Dictionary<string, List<long>>>(newConfig);
                    foreach (var type in _typeMallIDs)
                    {
                        var _mallIds = type.Value.Distinct();
                        foreach (var mallid in _mallIds)
                        {
                            if (_newMallType.ContainsKey(mallid))
                            {
                                _newMallType[mallid].Add(type.Key);
                            }
                            else
                            {
                                _newMallType.Add(mallid, new List<string> { type.Key });
                            }
                        }
                    }
                    MallTypes = _newMallType;
                    //配置处理完成后再订阅
                    if (string.IsNullOrWhiteSpace(ExConfigValue))
                    {
                        //重新订阅
                        Subscribe(ConnectionString);
                    }
                }
            }
            ExConfigValue = newConfig;
        }
    }
    /// <summary>
    /// 带处理类型的单个订阅队列
    /// </summary>
    /// <typeparam name="TRequest">MQRequest</typeparam>
    /// <typeparam name="TRequestModel">MQRequestData</typeparam>
    /// <typeparam name="TResponseModel">ResponseModel</typeparam>
    public abstract class BaseMQSubscribeJobUseMallType<TRequest, TRequestModel, TResponseModel> : BaseMQSubscribeJobUseMallType
        where TRequestModel : IMQMessageModel
        where TRequest : MQBaseRequest<TRequestModel>, new()
        where TResponseModel : Mc.Custom.ClientApp.Service.ContractModel.ResponseModel
    {
        protected override bool MessageReceived(string msg)
        {
            var requestData = JsonConvert.DeserializeObject<TRequestModel>(msg);
            if (MallTypes.ContainsKey(requestData.GetMallID()))
            {

                foreach (var item in MallTypes[requestData.GetMallID()])
                {
                    TRequest request = new TRequest()
                    {
                        MallType = item,
                        Data = requestData,
                    };
                    //异步转同步
                    SendRequest(request).GetAwaiter().GetResult();
                }
            }
            return true;
        }
        /// <summary>
        /// 发送请求方法
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        protected abstract Task<TResponseModel> SendRequestTask(TRequest request);

        /// <summary>
        /// 发送请求-包裹异常处理及debug记录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        protected virtual async Task SendRequest(TRequest request)
        {
            try
            {
                var response = await SendRequestTask(request);
#if DEBUG
                if (response.Code == 1)
                {
                    Mc.Util.LocalLog.GetInstance.LogInfo($"MallID:{request.Data.GetMallID()},UID:{request.Data.GetUID()},MallType:{request.MallType},{JobName}, 正确处理");
                }
                else
                {
                    Mc.Util.LocalLog.GetInstance.LogInfo($"MallID:{request.Data.GetMallID()},UID:{request.Data.GetUID()},MallType:{request.MallType},{JobName},处理异常, {response.Message}");
                    //throw new Exception($"MallID:{request.Data.GetMallID()},UID:{request.Data.GetUID()},{JobName},{response.Message}");
                }
#endif
            }
            catch (Exception ex)
            {
                Mc.Util.LocalLog.GetInstance.LogError(ex.Message, ex);
            }
        }
    }

    /// <summary>
    /// 带处理类型的单个订阅队列 - NoResult
    /// </summary>
    /// <typeparam name="TRequest">MQRequest</typeparam>
    /// <typeparam name="TRequestModel">MQRequestData</typeparam>
    public abstract class BaseMQSubscribeJobUseMallType<TRequest, TRequestModel> : BaseMQSubscribeJobUseMallType<TRequest, TRequestModel, MQNoResultResponse>
    where TRequestModel : IMQMessageModel
    where TRequest : MQBaseRequest<TRequestModel>, new()
    { }
    public abstract class SubBaseMQSubscribeJob : BaseMQSubscribeJobUseMallType
    {
        protected string exchangeType = null;
        public override async Task CheckUpdate()
        {
            var newConfig = await GetExConfig();
            //没有配置值的话
            if (string.IsNullOrWhiteSpace(newConfig))
            {
                //取消订阅
                CancelSubscribe();
                //MallIDs = new List<long>();
                MallTypes.Clear();
            }
            else
            {
                if (newConfig != ExConfigValue)
                {
                    //MallIDs = ConvertMallIDs(newConfig);
                    ///{"xtd":[10763,10764],"bjjrj":[10179]}
                    var _newMallType = new Dictionary<long, List<string>>();
                    var _typeMallIDs = JsonConvert.DeserializeObject<Dictionary<string, List<long>>>(newConfig);
                    foreach (var type in _typeMallIDs)
                    {
                        var _mallIds = type.Value.Distinct();
                        foreach (var mallid in _mallIds)
                        {
                            if (_newMallType.ContainsKey(mallid))
                            {
                                _newMallType[mallid].Add(type.Key);
                            }
                            else
                            {
                                _newMallType.Add(mallid, new List<string> { type.Key });
                            }
                        }
                    }
                    MallTypes = _newMallType;
                    //配置处理完成后再订阅
                    if (string.IsNullOrWhiteSpace(ExConfigValue))
                    {
                        //重新订阅
                        //Subscribe();
                    }
                }
            }
            ExConfigValue = newConfig;
        }

        public override async Task Start()
        {
            await CheckUpdate();
            Subscribe();
        }

        /// <summary>
        /// 订阅消息
        /// </summary>
        /// <param name="connectionString">消息订阅服务器</param>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public virtual bool Subscribe()
        {
            Mc.Util.LocalLog.GetInstance.LogInfo("订阅消息:" + JobName);
            try
            {
                //订阅
                var flag = SubscribeMQ(CreateMQConfig());

                if (flag == false)
                {
                    Mc.Util.LocalLog.GetInstance.LogInfo(JobName + "-订阅失败");
                }
                else
                {
                    SubscribeCount++;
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
        /// 创建连接MQ的配置对象
        /// </summary>
        /// <returns></returns>
        protected virtual ClientConfiguration CreateMQConfig()
        {
            var config = new ClientConfiguration
            {
                Uri = ConnectionString,
                Name = MQConfigName,
                SerializerType = SerializerType.NewtonsoftJson
            };
            if (!string.IsNullOrEmpty(exchangeType))
            {
                Dictionary<string, ExchangeConfiguration> exConfig = new Dictionary<string, ExchangeConfiguration>();
                switch (exchangeType)
                {
                    case ExchangeType.Topic:
                        exConfig.Add(ExChange, new ExchangeConfiguration(ExChange, exchangeType: ExchangeType.Topic));
                        break;
                }
                config.ExchangeConfigurations = exConfig;
            }
            return config;
        }

        /// <summary>
        /// 创建并订阅队列
        /// </summary>
        /// <param name="config"></param>
        /// <returns>是否订阅成功</returns>
        protected virtual bool SubscribeMQ(ClientConfiguration config)
        {
            var RabbitClient = ClientFactory.Create(config: config);
            return RabbitClient.Subscribe<string>(Queue, ExChange, RouteKey, msg => MessageReceived(msg));
        }

    }
}