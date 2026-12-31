using System.Linq;
using Mallcoo.Aliyun.OnsMq.Core.Config;
using Mallcoo.Aliyun.OnsMq.Core.Helper;
using Mallcoo.Aliyun.OnsMq.Core.Model;
using Mallcoo.Aliyun.OnsMq.Core.SDK;
using NLog;

namespace Mallcoo.Aliyun.OnsMq.Core.Server.Test.ConsumerServer
{
    public class DefiniteTimeConsumer
    {
        private static readonly ILog _logger = ClientHelper.GetLoggerProxy(LogManager.GetCurrentClassLogger());

        private static GroupConfigModel _config = OnsConfig.DefinitetimeConsumerConfig;
        private static readonly PushConsumer _consumer;
        private static readonly MyListener _myListener;
        private static DefiniteTimeConsumer _definiteTimeConsumer = new DefiniteTimeConsumer();

        static DefiniteTimeConsumer()
        {
            _consumer = ONSFactory.getInstance().createPushConsumer(_config.GetFactoryProperty());
            _logger.Info("消费者 Instance");
            _myListener = new MyListener(_config.GroupId);
            string topic = _config.Topics.Keys.First();
            string tag = _config.Topics[topic];
            _consumer.subscribe(topic, tag, _myListener);
            _logger.Info($"消费者 订阅 topic:{topic},consumerId:{_config.GroupId}");
            _consumer.start();
            _logger.Info("消费者 启动");
        }

        private DefiniteTimeConsumer()
        {
        }

        public static DefiniteTimeConsumer Instance()
        {
            return _definiteTimeConsumer;
        }
    }

    public class DefiniteTimeConsumerLinstener : MessageListener
    {
        private static readonly ILog _logger = ClientHelper.GetLoggerProxy(LogManager.GetCurrentClassLogger());

        public override ConsumerAction consume(Message message, ConsumeContext context)
        {
            if (message != null)
            {
                //Byte[] text = Encoding.Default.GetBytes(message.getBody());
                //string messageBody = Encoding.Default.GetString(text);
                string messageBody = message.getBody();
                _logger.Info($"消费者-消费消息--消息id：{message.getMsgID()}，消息内容：{messageBody}");
            }

            return ConsumerAction.CommitMessage;
        }
    }
}