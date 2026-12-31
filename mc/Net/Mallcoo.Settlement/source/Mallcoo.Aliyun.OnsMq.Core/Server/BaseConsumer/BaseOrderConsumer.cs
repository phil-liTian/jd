using System;
using System.Collections.Generic;
using System.Linq;
using Mallcoo.Aliyun.OnsMq.Core.Aspect;
using Mallcoo.Aliyun.OnsMq.Core.Helper;
using Mallcoo.Aliyun.OnsMq.Core.Model;
using Mallcoo.Aliyun.OnsMq.Core.SDK;
using NLog;

namespace Mallcoo.Aliyun.OnsMq.Core.Server.BaseConsumer
{
    /// <summary>
    /// 顺序消息消费者
    /// 适用于 分区顺序和全局顺序
    /// </summary>
    public class BaseOrderConsumer : MessageOrderListener, IControllable
    {
        private static readonly ILog _logger = ClientHelper.GetLoggerProxy(LogManager.GetCurrentClassLogger());
        private GroupConfigModel _config;
        private Func<Message, OrderConsumerAction> _func;
        private OrderConsumer _consumer;
        private string _consumerId;
        private Dictionary<string, IAspect> _aspects = new Dictionary<string, IAspect>();

        public Dictionary<string, IAspect> Aspects
        {
            get => _aspects;
            set => _aspects = value;
        }

        /// <summary>
        /// Ctor
        /// </summary>
        /// <param name="config"></param>
        /// <param name="func"></param>
        /// <exception cref="Exception"></exception>
        public BaseOrderConsumer(GroupConfigModel config, Func<Message, OrderConsumerAction> func)
        {
            _config = config ?? throw new Exception("GroupConfigModel is missing");
            _func = func ?? throw new Exception("OrderConsumerAction is missing");
            _consumer = ONSFactory.getInstance().createOrderConsumer(_config.GetFactoryProperty());
            _logger.Info($"OrderConsumerId:{_config.GroupId}-Init");

            if (_config == null || string.IsNullOrWhiteSpace(_config.GroupId))
            {
                throw new Exception("GroupId is missing");
            }

            _consumerId = _config.GroupId;

            if (_config.Topics == null || _config.Topics.Count == 0)
            {
                throw new Exception("config.Topics is missing");
            }

            foreach (var topicKey in _config.Topics.Keys)
            {
                string topic = topicKey;
                string tag = _config.Topics[topic];
                _consumer.subscribe(topic, tag, this);
                _logger.Info($"OrderConsumerId:{_consumerId}-Subscribe Topic:{topic}");
            }

            _consumer.start();
            _logger.Info($"OrderConsumerId:{_consumerId}-Start");
        }

        public override OrderConsumerAction consume(Message message, ConsumeOrderContext context)
        {
            bool hasAspect = _aspects != null && _aspects.Keys.Any();
            try
            {
                #region before

                var aspectContext = new Dictionary<string, object>();
                if (hasAspect)
                {
                    foreach (var aspectsKey in _aspects.Keys)
                    {
                        IAspect aspect = _aspects[aspectsKey];
                        aspect?.Before(aspectContext);
                    }
                }

                #endregion

                _logger.Debug($"OrderConsumerId:{_consumerId}-Consume-Before-MessageId:{message.getMsgID()}-MessageBody:{message.getBody()}");
                var status = _func?.Invoke(message);
                _logger.Debug($"OrderConsumerId:{_consumerId}-Consume-End-MessageId:{message.getMsgID()}-Success");

                #region after

                if (hasAspect)
                {
                    foreach (var aspectsKey in _aspects.Keys.Reverse())
                    {
                        IAspect aspect = _aspects[aspectsKey];
                        aspect?.After(aspectContext);
                    }
                }

                #endregion

                return status.GetValueOrDefault(OrderConsumerAction.Suspend);
            }
            catch (Exception e)
            {
                _logger.Error("OrderConsumerId-Error", e);

                #region exception

                if (hasAspect)
                {
                    foreach (var aspectsKey in _aspects.Keys)
                    {
                        IAspect aspect = _aspects[aspectsKey];
                        aspect?.Exception(e);
                    }
                }

                #endregion

                return OrderConsumerAction.Suspend;
            }
        }

        public void Start()
        {
            _consumer.start();
            _logger.Info($"OrderConsumerId:{_consumerId}-Start");
        }

        public void Shutdown()
        {
            _consumer.shutdown();
            _logger.Info($"OrderConsumerId:{_consumerId}-Shutdown");
        }
    }
}