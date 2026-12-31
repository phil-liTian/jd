using System;
using System.Linq;
using System.Text;
using Mallcoo.Aliyun.OnsMq.Core.Config;
using Mallcoo.Aliyun.OnsMq.Core.Helper;
using Mallcoo.Aliyun.OnsMq.Core.Model;
using Mallcoo.Aliyun.OnsMq.Core.SDK;
using NLog;

namespace Mallcoo.Aliyun.OnsMq.Core.Server.Test.ConsumerServer
{
    /// <summary>
    /// 
    /// </summary>
    public class MyOrderConsumer
    {
        private static readonly ILog _logger = ClientHelper.GetLoggerProxy(LogManager.GetCurrentClassLogger());

        private static readonly GroupConfigModel _mqConfig = OnsConfig.PartitionConsumerConfig;
        private static OrderConsumer _consumer;
        private static MyMsgOrderListener _myMsgOrderListener;

        private MyOrderConsumer()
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

        public static MyOrderConsumer Instance()
        {
            return new MyOrderConsumer();
        }
    }

    /// <summary>
    /// order消息的监听器
    /// </summary>
    class MyMsgOrderListener : MessageOrderListener
    {
        private static readonly ILog _logger = ClientHelper.GetLoggerProxy(LogManager.GetCurrentClassLogger());

        public override OrderConsumerAction consume(Message message, ConsumeOrderContext context)
        {
            Byte[] text = Encoding.Default.GetBytes(message.getBody());
            Console.WriteLine(Encoding.UTF8.GetString(text));
            _logger.Info($"消费者-消费消息--时间：{DateTime.Now}--消息id：{message.getMsgID()}，消息内容：{message.getMsgBody()}");
            return OrderConsumerAction.Success;
        }
    }
}