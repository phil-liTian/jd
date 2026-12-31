using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.MQ;
using Mc.Custom.MQ.Service.Models;
using Mc.Custom.MQ.Service.Util;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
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
    /// topic多队列模式订阅
    /// </summary>
    public abstract class BaseMQTopicSubscribeJob : IMQSubscribeJob
    {
        protected string ExChange;
        protected string RouteKey;
        protected string Queue;
        protected string MQConfigName;
        protected string ConnectionString;
        protected List<long> MallIDs = new List<long>();
        protected Dictionary<long, List<string>> MallTypes = new Dictionary<long, List<string>>();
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
                MallTypes.Clear();
            }
            else
            {
                if (newConfig != ExConfigValue)
                {
                    var exConfig = ConvertMallIDs(newConfig);
                    var _mallTypeDic = exConfig.Item1;
                    var newMallIDs = exConfig.Item2;

                    var _tuple = Tools.GetAddAndRemoveItems(MallIDs, newMallIDs);


                    var addList = _tuple.Item1;
                    var removeList = _tuple.Item2;


                    MallTypes = _mallTypeDic;
                    MallIDs = newMallIDs;
                    //配置处理完成后再订阅
                    foreach (var item in addList)
                    {
                        Subscribe(ConnectionString, item);
                    }

                    foreach (var item in removeList)
                    {
                        CancelSubscribe(item);
                    }
                }
            }
            ExConfigValue = newConfig;
        }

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

        public virtual bool Subscribe(string connectionString, long mallId)
        {
            string mallIdString = mallId.ToString();
            string queueName = BuildQueueName(mallId);
            string routeKey = BuildRouteKey(mallId);
            string configName = BuildMQConfigName(mallId);
            string jobName = BuildJobName(mallId);
            Mc.Util.LocalLog.GetInstance.LogInfo("订阅消息:" + jobName);
            try
            {
                var config = new ClientConfiguration
                {
                    Uri = connectionString,
                    Name = MQConfigName,
                    SerializerType = SerializerType.NewtonsoftJson,
                    ExchangeConfigurations = new Dictionary<string, ExchangeConfiguration>()
                    {
                        { ExChange, new ExchangeConfiguration(ExChange, exchangeType: RabbitMQ.Client.ExchangeType.Topic) }
                    }
                };
                //配置
                var RabbitClient = ClientFactory.Create(config: config);
                //订阅
                var flag = RabbitClient.Subscribe<string>(queueName, ExChange, routeKey, msg => MessageReceivedFunc(msg));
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
            catch (Exception ex)
            {
                Mc.Util.LocalLog.GetInstance.LogInfo(jobName + "-订阅失败");
                Mc.Util.LocalLog.GetInstance.LogError(jobName + "-订阅失败," + ex.Message, ex);
            }
            return false;
        }
        /// <summary>
        /// 转换配置信息
        /// </summary>
        /// <param name="configValue"></param>
        /// <returns></returns>
        protected virtual Tuple<Dictionary<long, List<string>>, List<long>> ConvertMallIDs(string configValue)
        {
            var _mallIdDic = JsonConvert.DeserializeObject<Dictionary<string, IEnumerable<long>>>(configValue);
            var _mallTypeDic = new Dictionary<long, List<string>>();
            var newMallIDs = new List<long>();
            foreach (var item in _mallIdDic)
            {
                foreach (var _malld in item.Value)
                {
                    newMallIDs.Add(_malld);
                    if (!_mallTypeDic.ContainsKey(_malld))
                    {
                        _mallTypeDic.Add(_malld, new List<string>());
                    }
                    _mallTypeDic[_malld].Add(item.Key);
                }
            }
            newMallIDs = newMallIDs.Distinct().ToList();
            return new Tuple<Dictionary<long, List<string>>, List<long>>(_mallTypeDic, newMallIDs);
        }

        public virtual async Task Start()
        {
            await CheckUpdate();
        }

        /// <summary>
        /// 接收消息
        /// </summary>
        /// <param name="msg"></param>
        /// <returns></returns>
        protected abstract bool MessageReceived(string msg);

        /// <summary>
        /// 接收消息 - 带异常处理
        /// </summary>
        /// <param name="msg"></param>
        /// <returns></returns>
        protected virtual bool MessageReceivedFunc(string msg)
        {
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
                string type;
                if (MallTypes.ContainsKey(basic.GetMallId()))
                {
                    type = string.Join(",", MallTypes);
                }
                else
                {
                    type = string.Empty;
                }
                LogError(basic.GetMallId(), basic.GetUserId(), type, msg, null, ex);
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
                if (mallId > 0)
                {
                    string configName = BuildMQConfigName(mallId);
                    string jobName = BuildJobName(mallId);

                    Mc.Util.LocalLog.GetInstance.LogInfo(jobName + "-取消订阅");
                    ClientFactory.DisposeClient(configName);
                    SubscribeCount--;
                }
                else
                {
                    foreach (var item in MallIDs)
                    {
                        string configName = BuildMQConfigName(item);
                        string jobName = BuildJobName(item);

                        Mc.Util.LocalLog.GetInstance.LogInfo(jobName + "-取消订阅");
                        ClientFactory.DisposeClient(configName);
                        SubscribeCount--;
                    }
                }
            }
        }

        /// <summary>
        /// 移除队列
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
                    res.JToken = entity;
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
    /// topic多队列模式订阅
    /// </summary>
    /// <typeparam name="TRequest"></typeparam>
    /// <typeparam name="TRequestModel"></typeparam>
    /// <typeparam name="TResponse"></typeparam>
    public abstract class BaseMQTopicSubscribeJob<TRequest, TRequestModel, TResponse> : BaseMQTopicSubscribeJob
        where TRequestModel : IMQMessageModel
        where TRequest : MQBaseRequest<TRequestModel>, new()
        where TResponse : ResponseModel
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
        protected abstract Task<TResponse> SendRequestTask(TRequest request);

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
    /// topic多队列模式订阅
    /// </summary>
    /// <typeparam name="TRequest"></typeparam>
    /// <typeparam name="TRequestModel"></typeparam>
    public abstract class BaseMQTopicSubscribeJob<TRequest, TRequestModel> : BaseMQTopicSubscribeJob<TRequest, TRequestModel, MQNoResultResponse>
    where TRequestModel : IMQMessageModel
    where TRequest : MQBaseRequest<TRequestModel>, new()
    { }

    /// <summary>
    /// topic单队列模式订阅
    /// </summary>
    public abstract class BaseMQTopicSubscribeJobSingle : BaseMQTopicSubscribeJob
    {
        public override string BuildQueueName(long mallId)
        {
            return Queue.Replace("{mallid}", "*");
        }
        public override string BuildRouteKey(long mallId)
        {
            return RouteKey.Replace("{mallid}", "*");
        }
        public override string BuildMQConfigName(long mallId)
        {
            return $"{MQConfigName}_all";
        }
        public override string BuildJobName(long mallId)
        {
            return $"{JobName}(*)";
        }

        public override async Task CheckUpdate()
        {
            var newConfig = await GetExConfig();
            //没有配置值的话
            if (string.IsNullOrWhiteSpace(newConfig))
            {
                //取消订阅
                CancelSubscribe(10000);
                //MallIDs = new List<long>();
                //MallTypes = new Dictionary<long, List<string>>();
                ExConfigValue = newConfig;
            }
            else
            {
                if (newConfig != ExConfigValue)
                {
                    if (string.IsNullOrWhiteSpace(ExConfigValue))
                    {
                        //重新订阅
                        Subscribe(ConnectionString, 10000);
                    }
                    var exConfig = ConvertMallIDs(newConfig);
                    var _mallTypeDic = exConfig.Item1;
                    var newMallIDs = exConfig.Item2;
                    ///{"xtd":[10763,10764],"bjjrj":[10179]}
                    MallTypes = _mallTypeDic;
                    MallIDs = newMallIDs;
                    ExConfigValue = newConfig;
                }
            }
        }
    }
    /// <summary>
    /// topic单队列模式订阅
    /// </summary>
    /// <typeparam name="TRequest"></typeparam>
    /// <typeparam name="TRequestModel"></typeparam>
    /// <typeparam name="TResponse"></typeparam>
    public abstract class BaseMQTopicSubscribeJobSingle<TRequest, TRequestModel, TResponse> : BaseMQTopicSubscribeJobSingle
        where TRequestModel : IMQMessageModel
        where TRequest : MQBaseRequest<TRequestModel>, new()
        where TResponse : ResponseModel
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
        protected abstract Task<TResponse> SendRequestTask(TRequest request);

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
    /// topic单队列模式订阅
    /// </summary>
    /// <typeparam name="TRequest"></typeparam>
    /// <typeparam name="TRequestModel"></typeparam>
    public abstract class BaseMQTopicSubscribeJobSingle<TRequest, TRequestModel> : BaseMQTopicSubscribeJobSingle<TRequest, TRequestModel, MQNoResultResponse>
        where TRequestModel : IMQMessageModel
        where TRequest : MQBaseRequest<TRequestModel>, new()
    { }
}
