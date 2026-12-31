using System;
using Mallcoo.Aliyun.OnsMq.Core.Helper;
using Mallcoo.Aliyun.OnsMq.Core.Model;
using Mallcoo.Aliyun.OnsMq.Core.SDK;
using Mallcoo.Aliyun.OnsMq.Core.Server.Test.ProducerServer;
using NLog;

namespace Mallcoo.Aliyun.OnsMq.Core.Server.BaseProducer
{
    /// <summary>
    /// 事务消息生产者
    /// </summary>
    public class BaseTranscationProducer : IProducer
    {
        #region Initialization

        private static readonly ILog _logger = ClientHelper.GetLoggerProxy(LogManager.GetCurrentClassLogger());
        private TransactionProducer _transactionProducer;
        private readonly GroupConfigModel _config;
        private string _producerId;

        /// <summary>
        /// 需要执行本地事务的server
        /// </summary>
        public ILocalTransactionServer TransactionServer { get; }

        #endregion

        public BaseTranscationProducer(GroupConfigModel config, ILocalTransactionServer server)
        {
            _config = config ?? throw new Exception("GroupConfigModel is missing");
            TransactionServer = server ?? throw new Exception("ILocalTransactionServer is missing");
            _producerId = config.GroupId;
            LocalTransactionChecker myChecker = new BaseLocalTransactionChecker(TransactionServer);
            _transactionProducer = ONSFactory.getInstance().createTransactionProducer(_config.GetFactoryProperty(), myChecker);
            //_transactionProducer.start();
            Start();
        }

        public void Start()
        {
            _transactionProducer.start();
            _logger.Info($"{_producerId}-BaseTranscationProducer Start");
        }

        public void Shutdown()
        {
            _transactionProducer.shutdown();
            _logger.Info($"{_producerId}-BaseTranscationProducer Shutdown");
        }

        public SendResultONS SendMessage(Message message)
        {
            SendResultONS res = null;
            try
            {
                LocalTransactionExecuter myLocalTransactionExecuter = new BaseLocalTransactionExecuter(TransactionServer);
                _logger.Debug($"Pre SendMessage-MessageId:{message.getMsgID()}");
                res = _transactionProducer.send(message.ConvertToUtf8(), myLocalTransactionExecuter);
                if (res != null && !string.IsNullOrWhiteSpace(res.getMessageId()))
                {
                    _logger.Debug($"ProducerId:{_producerId}-Topic:{message.getTopic()}-Tag:{message.getTag()}-BaseTranscationProducer SendMessage Success,MessageId:{res.getMessageId()}");
                }
            }
            //catch (ONSClientException e)
            //{
            //    _logger.Error($"ProducerId:{_producerId}-Topic:{message.getTopic()}-Tag:{message.getTag()}-BaseTranscationProducer SendMessage Error:{e.what()}", e);
            //    throw;
            //}
            catch (Exception e)
            {
                _logger.Error("SendMessage Other Error", e);
                throw;
            }

            return res;
        }


        #region Obsolete

        [Obsolete]
        public SendResultONS SendMessage(Message message, string shardingKey)
        {
            _logger.Warn("请调用SendMessage(Message message)方法");
            throw new System.NotImplementedException("请调用SendMessage(Message message)方法");
        }

        [Obsolete]
        public void SendOneway(Message message)
        {
            _logger.Warn("请调用SendMessage(Message message)方法");
            throw new System.NotImplementedException("请调用SendMessage(Message message)方法");
        }

        [Obsolete]
        public void SendAsync(Message message, SendCallback sendCallback)
        {
            _logger.Warn("请调用SendMessage(Message message)方法");
            throw new System.NotImplementedException("请调用SendMessage(Message message)方法");
        }

        #endregion

        public void Dispose()
        {
            _logger.Info("BaseTranscationProducer Dispose");
            GC.SuppressFinalize(this);
        }
    }
}