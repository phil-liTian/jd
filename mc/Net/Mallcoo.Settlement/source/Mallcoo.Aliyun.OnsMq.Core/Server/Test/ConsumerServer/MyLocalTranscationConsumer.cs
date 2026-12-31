using System.Linq;
using Mallcoo.Aliyun.OnsMq.Core.Config;
using Mallcoo.Aliyun.OnsMq.Core.Helper;
using Mallcoo.Aliyun.OnsMq.Core.Model;
using Mallcoo.Aliyun.OnsMq.Core.SDK;
using NLog;

namespace Mallcoo.Aliyun.OnsMq.Core.Server.Test.ConsumerServer
{
    public class MyLocalTranscationConsumer
    {
        private static readonly ILog _logger = ClientHelper.GetLoggerProxy(LogManager.GetCurrentClassLogger());

        private static readonly GroupConfigModel _config = OnsConfig.RoutineConsumerConfig;
        private static PushConsumer _consumer;
        private static MyListener _myListener;

        static MyLocalTranscationConsumer()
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

        private MyLocalTranscationConsumer()
        {
        }

        public static MyLocalTranscationConsumer Instance()
        {
            return new MyLocalTranscationConsumer();
        }
    }
}