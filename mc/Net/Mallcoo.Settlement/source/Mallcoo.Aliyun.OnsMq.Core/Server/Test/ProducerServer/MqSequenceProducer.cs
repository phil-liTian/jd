using System;
using System.Linq;
using Mallcoo.Aliyun.OnsMq.Core.Config;
using Mallcoo.Aliyun.OnsMq.Core.Helper;
using Mallcoo.Aliyun.OnsMq.Core.Model;
using Mallcoo.Aliyun.OnsMq.Core.SDK;
using NLog;

namespace Mallcoo.Aliyun.OnsMq.Core.Server.Test.ProducerServer
{
    /// <summary>
    /// 全局顺序
    /// </summary>
    public class MqSequenceProducer
    {
        private static readonly ILog _logger = ClientHelper.GetLoggerProxy(LogManager.GetCurrentClassLogger());
        private static readonly GroupConfigModel _mqConfig = OnsConfig.SequenceProducerConfig;
        private static OrderProducer _producer;

        static MqSequenceProducer()
        {
            _producer = ONSFactory.getInstance().createOrderProducer(_mqConfig.GetFactoryProperty());

            string topic = _mqConfig.Topics.Keys.First();

            _logger.Info($"OrderProducer对象创建,topic:{topic},producerId:{_mqConfig.GroupId}");
            _producer.start();
            _logger.Info("OrderProducer-start");
        }

        private MqSequenceProducer()
        {
        }

        public static MqSequenceProducer Instance()
        {
            return new MqSequenceProducer();
        }

        public void SendMessage(string messageBody, string shardingKey, string tag = "TagA")
        {
            string topic = _mqConfig.Topics.Keys.First();
            Message message = new Message(topic, tag, messageBody);
            try
            {
                var res = _producer.send(message, shardingKey);
                if (res != null && !string.IsNullOrWhiteSpace(res.getMessageId()))
                {
                    _logger.Info($"消息成功发送 topic:{topic},messageId:{res.getMessageId()}");
                }
            }
            catch (Exception e)
            {
                _logger.Error("发送消息异常", e);
            }
        }
    }
}