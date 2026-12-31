using System;
using Mallcoo.Aliyun.OnsMq.Core.Helper;
using Mallcoo.Aliyun.OnsMq.Core.Model;
using Mallcoo.Aliyun.OnsMq.Core.SDK;
using NLog;

namespace Mallcoo.Aliyun.OnsMq.Core.Server.BaseProducer
{
    /// <summary>
    /// 顺序消息生产者
    /// </summary>
    public class BaseOrderProducer : IProducer
    {
        #region Initialization

        private static readonly ILog _logger = ClientHelper.GetLoggerProxy(LogManager.GetCurrentClassLogger());

        private OrderProducer _orderProducer;

        //mq topic producerid consumerid的配置
        private GroupConfigModel _config;

        private string _producerId;

        private BaseOrderProducer()
        {
        }

        #endregion

        /// <summary>
        /// Ctor
        /// </summary>
        /// <param name="config"></param>
        public BaseOrderProducer(GroupConfigModel config)
        {
            _config = config ?? throw new Exception("GroupConfigModel is missing");
            _producerId = config.GroupId;
            _orderProducer = ONSFactory.getInstance().createOrderProducer(config.GetFactoryProperty());
            //默认启动
            Start();
        }

        public void Start()
        {
            _orderProducer.start();
            _logger.Info($"{_producerId} BaseOrderProducer Start");
        }

        public void Shutdown()
        {
            _orderProducer.shutdown();
            _logger.Info($"{_producerId} BaseOrderProducer Shutdown");
        }

        #region Obsolete

        /// <summary>
        /// 顺序消息没有此方法
        /// </summary>
        /// <param name="message"></param>
        /// <exception cref="NotImplementedException"></exception>
        [Obsolete]
        public void SendOneway(Message message)
        {
            _logger.Warn("OrderProducer顺序消息不能sendOneway，请使用SendMessage方法！");
            throw new NotImplementedException("OrderProducer顺序消息不能sendOneway，请使用SendMessage方法！");
        }

        /// <summary>
        /// 顺序消息没有此异步发送
        /// </summary>
        /// <param name="message"></param>
        /// <param name="sendCallback"></param>
        /// <exception cref="NotImplementedException"></exception>
        [Obsolete]
        public void SendAsync(Message message, SendCallback sendCallback)
        {
            _logger.Warn("OrderProducer顺序消息不能sendAsync，请使用SendMessage方法！");
            throw new NotImplementedException("OrderProducer顺序消息不能sendAsync，请使用SendMessage方法！");
        }

        #endregion

        public void Dispose()
        {
            _logger.Info("BaseOrderProducer Dispose");
            GC.SuppressFinalize(this);
        }

        /// <summary>
        /// 默认全局顺序
        /// </summary>
        /// <param name="message"></param>
        /// <returns></returns>
        public SendResultONS SendMessage(Message message)
        {
            _logger.Info("不指定shardingKey，则默认为全局顺序");
            return SendMessage(message, "Global");
        }

        /// <summary>
        /// 顺序消息生产者 发送消息
        /// </summary>
        /// <param name="message"></param>
        /// <param name="shardingKey"></param>
        /// <returns></returns>
        public SendResultONS SendMessage(Message message, string shardingKey)
        {
            SendResultONS res = null;
            try
            {
                res = _orderProducer.send(message.ConvertToUtf8(), shardingKey);
                if (res != null && !string.IsNullOrWhiteSpace(res.getMessageId()))
                {
                    _logger.Info($"ProducerId:{_producerId}-Topic:{message.getTopic()}-SendMessage Success,MessageId:{res.getMessageId()}");
                }
            }
            catch (Exception e)
            {
                _logger.Error($"ProducerId:{_producerId}-Topic:{message.getTopic()}-SendMessage Error", e);
                throw;
            }

            return res;
        }

        public void sendOneway(Message message)
        {
            throw new NotImplementedException();
        }

        public void sendAsync(Message message, SendCallback sendCallback)
        {
            throw new NotImplementedException();
        }
    }
}