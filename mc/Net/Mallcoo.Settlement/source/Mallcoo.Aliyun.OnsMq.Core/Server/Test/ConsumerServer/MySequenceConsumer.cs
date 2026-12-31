using System.Linq;
using Mallcoo.Aliyun.OnsMq.Core.Config;
using Mallcoo.Aliyun.OnsMq.Core.Helper;
using Mallcoo.Aliyun.OnsMq.Core.Model;
using Mallcoo.Aliyun.OnsMq.Core.SDK;
using NLog;

namespace Mallcoo.Aliyun.OnsMq.Core.Server.Test.ConsumerServer
{
    public class MySequenceConsumer
    {
        private static readonly ILog _logger = ClientHelper.GetLoggerProxy(LogManager.GetCurrentClassLogger());

        private static readonly GroupConfigModel _mqConfig = OnsConfig.SequenceConsumerConfig;
        private OrderConsumer _consumer;
        private static MyMsgOrderListener _myMsgOrderListener;

        private MySequenceConsumer()
        {
            _consumer = ONSFactory.getInstance().createOrderConsumer(_mqConfig.GetFactoryProperty());
            _logger.Info("MyOrderConsumer对象创建");
            _myMsgOrderListener = new MyMsgOrderListener();
            string topic = _mqConfig.Topics.Keys.First();
            string tag = _mqConfig.Topics[topic];
            _consumer.subscribe(topic, tag, _myMsgOrderListener);
            _logger.Info($"MyOrderConsumer订阅成功,topic:{topic},tag:{tag},consumerId:{_mqConfig.GroupId}");
            _consumer.start();
            _logger.Info("MyOrderConsumer-start");
        }

        public static MySequenceConsumer Instance()
        {
            return new MySequenceConsumer();
        }
    }
}