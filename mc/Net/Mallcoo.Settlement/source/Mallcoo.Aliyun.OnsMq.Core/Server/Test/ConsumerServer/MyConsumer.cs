using System.Linq;
using Mallcoo.Aliyun.OnsMq.Core.Config;
using Mallcoo.Aliyun.OnsMq.Core.Helper;
using Mallcoo.Aliyun.OnsMq.Core.Model;
using Mallcoo.Aliyun.OnsMq.Core.SDK;
using NLog;

namespace Mallcoo.Aliyun.OnsMq.Core.Server.Test.ConsumerServer
{
    /// <summary>
    /// 消费单例 监听器
    /// </summary>
    public class MyConsumer
    {
        private static readonly ILog _logger = ClientHelper.GetLoggerProxy(LogManager.GetCurrentClassLogger());

        private static GroupConfigModel _config = OnsConfig.SimpleConsumerConfig;
        private static MyConsumer _myConsumer;
        private static PushConsumer _consumer;
        private static MyListener _myListener;

        private static readonly object ObjLock = new object();

        private MyConsumer()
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

        public static MyConsumer Instance()
        {
            if (_myConsumer == null)
            {
                lock (ObjLock)
                {
                    if (_myConsumer == null)
                    {
                        _myConsumer = new MyConsumer();
                    }
                }
            }

            return _myConsumer;
        }
    }

    public class MyListener : MessageListener
    {
        private static readonly ILog _logger = ClientHelper.GetLoggerProxy(LogManager.GetCurrentClassLogger());

        private string _consumerId;

        public MyListener(string consumerId)
        {
            _consumerId = consumerId;
        }

        /// <summary>
        ///  消费的具体逻辑
        /// </summary>
        /// <param name="message"></param>
        /// <param name="context"></param>
        /// <returns></returns>
        public override ConsumerAction consume(Message message, ConsumeContext context)
        {
            if (message != null)
            {
                //Byte[] text = Encoding.Default.GetBytes(message.getBody());
                //string messageBody = Encoding.Default.GetString(text);
                string messageBody = message.getBody();
                _logger.Info($"消费者{_consumerId}-消费消息--消息id：{message.getMsgID()}，消息内容：{messageBody}");
            }

            return ConsumerAction.CommitMessage;
        }
    }
}