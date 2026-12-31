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
    /// 生产者
    /// </summary>
    public class MyProducer
    {
        private static readonly ILog _logger = ClientHelper.GetLoggerProxy(LogManager.GetCurrentClassLogger());
        private static readonly GroupConfigModel _mqConfig = OnsConfig.SimpleProducerConfig;
        private static MyProducer _myProducer;
        private static Producer _producer;
        private static readonly object ObjLock = new object();

        /// <summary>
        /// 私有构造ss
        /// </summary>
        private MyProducer()
        {
            _producer = ONSFactory.getInstance().createProducer(_mqConfig.GetFactoryProperty());
            _logger.Info("MyProducer 生产者 Instance");
            _producer.start();
            _logger.Info("MyProducer 生产者 启动");
        }

        /// <summary>
        /// 可以改成静态实现
        /// </summary>
        /// <returns></returns>
        public static MyProducer Instance()
        {
            if (_myProducer == null)
            {
                //double check
                lock (ObjLock)
                {
                    if (_myProducer == null)
                    {
                        _myProducer = new MyProducer();
                    }
                }
            }

            return _myProducer;
        }

        /// <summary>
        /// 生产消息
        /// </summary>
        /// <param name="msgBody"></param>
        /// <param name="tag"></param>
        public void SendMessage(string msgBody, String tag = "TagA")
        {
            string topic = _mqConfig.Topics.Keys.First();
            Message msg = new Message(topic, tag, msgBody);
            msg.setKey(Guid.NewGuid().ToString());
            try
            {
                if (_producer == null)
                {
                    Instance();
                }

                SendResultONS sendResult = _producer?.send(msg);
                if (sendResult != null && !string.IsNullOrWhiteSpace(sendResult.getMessageId()))
                {
                    _logger.Info($"MyProducer 发送消息成功，messageid：{sendResult.getMessageId()}");
                }
            }
            catch (Exception ex)
            {
                _logger.Error("MyProducer send异常", ex);
            }
        }

        /// <summary>
        /// 关闭
        /// </summary>
        public static void ShutDown()
        {
            _producer?.shutdown();
        }

        /// <summary>
        /// 用于销毁对象
        /// </summary>
        public static void Dispose()
        {
            _producer?.Dispose();
        }
    }
}