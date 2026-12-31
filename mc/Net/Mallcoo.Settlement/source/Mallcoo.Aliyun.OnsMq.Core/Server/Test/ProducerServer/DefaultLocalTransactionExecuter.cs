using System;
using System.Text;
using Mallcoo.Aliyun.OnsMq.Core.Helper;
using Mallcoo.Aliyun.OnsMq.Core.SDK;
using NLog;

namespace Mallcoo.Aliyun.OnsMq.Core.Server.Test.ProducerServer
{
    public class DefaultLocalTransactionExecuter : LocalTransactionExecuter
    {
        private static readonly ILog _logger = ClientHelper.GetLoggerProxy(LogManager.GetCurrentClassLogger());

        private ILocalTransactionServer _server;

        public DefaultLocalTransactionExecuter(ILocalTransactionServer server)
        {
            _server = server;
        }

        ~DefaultLocalTransactionExecuter()
        {
        }

        public override TransactionStatus execute(Message value)
        {
            byte[] bytes = Encoding.Default.GetBytes(value.getBody());
            string msg = Encoding.UTF8.GetString(bytes);
//            _logger.Info(
//                $"execute topic: {value.getTopic()}, tag:{value.getTag()}, key:{value.getKey()}, msgId:{value.getMsgID()},msgbody:{msg}, userProperty:{value.getUserProperties("VincentNoUser")}"
//            );

            // 消息 ID(有可能消息体一样，但消息 ID 不一样。当前消息 ID 在控制台无法查询)
            string msgId = value.getMsgID();

            // 消息体内容进行 crc32, 也可以使用其它的如 MD5
            // 消息 ID 和 crc32id 主要是用来防止消息重复
            // 如果要求消息绝对不重复，推荐做法是对消息体 body 使用 crc32或 md5来防止重复消息
            TransactionStatus transactionStatus = TransactionStatus.Unknow;
            try
            {
                //本地事务执行结果
                transactionStatus = _server.DoTransaction(value);
                _logger.Info($"Executer执行 messageId:{value.getMsgID()} 本地事务状态{transactionStatus.GetHashCode()}");
            }
            catch (Exception e)
            {
                _logger.Error("事务异常", e);
            }

            return transactionStatus;
        }

        public Boolean CheckIsOk()
        {
            return true;
        }
    }
}