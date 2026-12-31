using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Mallcoo.Aliyun.OnsMq.Core.Aspect;
using Mallcoo.Aliyun.OnsMq.Core.Helper;
using Mallcoo.Aliyun.OnsMq.Core.Model;
using Mallcoo.Aliyun.OnsMq.Core.SDK;
using NLog;

namespace Mallcoo.Aliyun.OnsMq.Core.Server.BaseConsumer
{
    /// <summary>
    /// 普通消息公共消费者
    /// 适用于：普通消息、定时消息、事务消息
    /// </summary>
    public class BaseConsumer : MessageListener, IControllable
    {
        #region Init

        private static readonly ILog _logger = ClientHelper.GetLoggerProxy(LogManager.GetCurrentClassLogger());
        private GroupConfigModel _config;
        private Func<Message, ConsumerAction> _func;
        private PushConsumer _consumer;
        private string _consumerId;

        private Dictionary<string, IAspect> _aspects = new Dictionary<string, IAspect>();

        public Dictionary<string, IAspect> Aspects
        {
            get => _aspects;
            set => _aspects = value;
        }

        #endregion

        /// <summary>
        /// Ctor
        /// </summary>
        /// <param name="config">消费者的配置项</param>
        /// <param name="func"></param>
        public BaseConsumer(GroupConfigModel config, Func<Message, ConsumerAction> func)
        {
            _config = config ?? throw new Exception("GroupConfigModel is missing");
            _func = func ?? throw new Exception("func is missing");
            _consumer = ONSFactory.getInstance().createPushConsumer(_config.GetFactoryProperty());
            _logger.Info($"ConsumerId:{_config.GroupId}-Init");

            if (_config == null || string.IsNullOrWhiteSpace(_config.GroupId))
            {
                throw new Exception("GroupId is missing");
            }

            _consumerId = _config.GroupId;

            if (_config.Topics == null || _config.Topics.Count == 0)
            {
                throw new Exception("config.Topics is missing");
            }

            //订阅多个
            foreach (var topicKey in _config.Topics.Keys)
            {
                string topic = topicKey;
                string tag = _config.Topics[topic];
                _consumer.subscribe(topic, tag, this);
                _logger.Info($"ConsumerId:{_consumerId}-Subscribe Topic:{topic}");
            }

            _consumer.start();
            _logger.Info($"ConsumerId:{_consumerId}-Start");
        }

        /// <summary>
        /// 消费
        /// </summary>
        /// <param name="message"></param>
        /// <param name="context"></param>
        /// <returns></returns>
        public override ConsumerAction consume(Message message, ConsumeContext context)
        {
            //是否包含切面加强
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

                _logger.Debug($"ConsumerId:{_consumerId}-Consume-Before-MessageId:{message.getMsgID()}-MessageBody:{message.getBody()}");
                var status = _func?.Invoke(message);
                _logger.Debug($"ConsumerId:{_consumerId}-Consume-End-MessageId:{message.getMsgID()}-Success");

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

                return status.GetValueOrDefault(ConsumerAction.ReconsumeLater);
            }
            catch (Exception e)
            {
                _logger.Error("Consume Error", e);

                #region exception

                //excetion
                if (hasAspect)
                {
                    foreach (var aspectsKey in _aspects.Keys)
                    {
                        IAspect aspect = _aspects[aspectsKey];
                        aspect?.Exception(e);
                    }
                }

                #endregion

                return ConsumerAction.ReconsumeLater;
            }
        }

        public void Start()
        {
            Task.Run(() =>
            {
                _consumer.start();
                _logger.Info($"ConsumerId:{_consumerId}-Start");
                Thread.Sleep(-1);
            });
        }

        public void Shutdown()
        {
            _consumer.shutdown();
            _logger.Info($"ConsumerId:{_consumerId}-Shutdown");
        }
    }
}