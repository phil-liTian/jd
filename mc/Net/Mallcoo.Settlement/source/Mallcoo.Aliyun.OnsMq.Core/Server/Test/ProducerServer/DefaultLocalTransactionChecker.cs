using System;
using Mallcoo.Aliyun.OnsMq.Core.Helper;
using Mallcoo.Aliyun.OnsMq.Core.SDK;
using NLog;

namespace Mallcoo.Aliyun.OnsMq.Core.Server.Test.ProducerServer
{
    public class DefaultLocalTransactionChecker : LocalTransactionChecker
    {
        private static readonly ILog _logger = ClientHelper.GetLoggerProxy(LogManager.GetCurrentClassLogger());

        private ILocalTransactionServer _server;

        public DefaultLocalTransactionChecker(ILocalTransactionServer server)
        {
            _server = server;
        }

        public override TransactionStatus check(Message value)
        {
//            _logger.Info(
//                $"check topic: {value.getTopic()}, tag:{value.getTag()}, key:{value.getKey()}, msgId:{value.getMsgID()},msgbody:{value.getBody()}, userProperty:{value.getUserProperties("VincentNoUser")}");
            // 消息 ID(有可能消息体一样，但消息 ID 不一样。当前消息 ID 在控制台无法查询)
            string msgId = value.getMsgID();
            // 消息体内容进行 crc32, 也可以使用其它的如 MD5
            // 消息 ID 和 crc32id 主要是用来防止消息重复
            // 如果业务本身是幂等的， 可以忽略，否则需要利用 msgId 或 crc32Id 来做幂等
            // 如果要求消息绝对不重复，推荐做法是对消息体 body 使用 crc32或 md5来防止重复消息 
            TransactionStatus transactionStatus = TransactionStatus.Unknow;
            try
            {
                //本地事务执行结果
                transactionStatus = _server.CheckTransactionStatus(value);
                _logger.Info($"Checker-messageId:{value.getMsgID()}-Status:{transactionStatus.GetHashCode()}");
            }
            catch (Exception e)
            {
                _logger.Error("check Error", e);
            }

            return transactionStatus;
        }
    }
}