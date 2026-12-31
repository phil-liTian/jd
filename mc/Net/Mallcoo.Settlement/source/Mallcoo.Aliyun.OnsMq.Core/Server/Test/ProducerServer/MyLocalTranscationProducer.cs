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
    /// 本地事务
    /// </summary>
    public class MyLocalTranscationProducer
    {
        private static readonly ILog _logger = ClientHelper.GetLoggerProxy(LogManager.GetCurrentClassLogger());
        private static TransactionProducer _producer;
        private static GroupConfigModel _config = OnsConfig.RoutineProducerConfig;

        private static ILocalTransactionServer _server;

        public static ILocalTransactionServer Server
        {
            get => _server;
            set => _server = value;
        }

        static MyLocalTranscationProducer()
        {
            LocalTransactionChecker myChecker = new DefaultLocalTransactionChecker(_server);
            _producer = ONSFactory.getInstance().createTransactionProducer(_config.GetFactoryProperty(), myChecker);
            string topic = _config.Topics.Keys.First();
            _logger.Info($"MyLocalTranscationProducer创建 topic：{topic}");
            _producer.start();
            _logger.Info("MyLocalTranscationProducer start");
        }

        private MyLocalTranscationProducer()
        {
        }

        public static MyLocalTranscationProducer Instance()
        {
            return new MyLocalTranscationProducer();
        }

        /// <summary>
        /// 发送事务消息
        /// </summary>
        /// <param name="message"></param>
        /// <returns></returns>
        public SendResultONS SendMessage(Message message)
        {
            SendResultONS res = null;
            try
            {
                LocalTransactionExecuter myLocalTransactionExecuter = new DefaultLocalTransactionExecuter(_server);
                _logger.Info("发送消息");
                res = _producer.send(message, myLocalTransactionExecuter);
                if (res != null && !string.IsNullOrWhiteSpace(res.getMessageId()))
                {
                    _logger.Info($"事务消息发送成功，现在是半消息，消息id：{res.getMessageId()}");
                }
            }
            //catch (ONSClientException e)
            //{
            //    _logger.Error($"exception of sendmsg:{e.what()}", e);
            //}
            catch (Exception e)
            {
                _logger.Error("SendMessage异常", e);
            }

            return res;
        }
    }
}