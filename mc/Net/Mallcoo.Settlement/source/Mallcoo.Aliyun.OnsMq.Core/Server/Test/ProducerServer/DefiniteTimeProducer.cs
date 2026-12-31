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
    /// 定时延时
    /// </summary>
    [Obsolete]
    public class DefiniteTimeProducer
    {
        private static readonly ILog _logger = ClientHelper.GetLoggerProxy(LogManager.GetCurrentClassLogger());
        private static readonly Producer _producer;
        private static readonly GroupConfigModel _config = OnsConfig.DefinitetimeProducerConfig;

        static DefiniteTimeProducer()
        {
            _producer = ONSFactory.getInstance().createProducer(_config.GetFactoryProperty());
            _producer.start();
        }

        private DefiniteTimeProducer()
        {
        }

        public static DefiniteTimeProducer Instance()
        {
            return new DefiniteTimeProducer();
        }

        /// <summary>
        /// 发送消息
        /// </summary>
        /// <param name="messageBody"></param>0
        /// <param name="tag"></param>
        public void SendMessage(string messageBody, string tag)
        {
            string topic = _config.Topics.Keys.First();
//            string tag = _config.Topics[topic];
            var message = new Message(topic, tag, messageBody);
            long deliverTime = DateHelper.GetTimeSpan(DateTime.Now) + 10000;
            //定时消息  当前时间+10s 后执行
            /*特别注意这里必须要是 unix的时间戳 单位毫秒*/
            message.setStartDeliverTime(deliverTime);
            _logger.Info("应该是延迟十秒钟执行");
            try
            {
                var res = _producer.send(message);
                if (res != null && !string.IsNullOrWhiteSpace(res.getMessageId()))
                {
                    _logger.Info($"发送消息成功,messageId:{res.getMessageId()}，时间：{DateTime.Now}");
                }
            }
            catch (Exception e)
            {
                _logger.Error("异常", e);
            }
        }
    }
}