using System;
using Mallcoo.Aliyun.OnsMq.Core.Helper;
using Mallcoo.Aliyun.OnsMq.Core.Model;
using Mallcoo.Aliyun.OnsMq.Core.SDK;
using NLog;

namespace Mallcoo.Aliyun.OnsMq.Core.Server.BaseProducer
{
    /// <summary>
    /// 普通消息生产者
    /// </summary>
    public class BaseProducer : IProducer
    {
        #region Initialization

        private static readonly ILog _logger = ClientHelper.GetLoggerProxy(LogManager.GetCurrentClassLogger());
        private GroupConfigModel _config;
        private string _producerId;

        /// <summary>
        /// 普通生产者
        /// </summary>
        private Producer _producer;

        /// <summary>
        /// 对外界不可达
        /// </summary>
        private BaseProducer()
        {
        }

        #endregion

        /// <summary>
        /// ctor
        /// </summary>
        public BaseProducer(GroupConfigModel config)
        {
            _config = config ?? throw new Exception("GroupConfigModel is missing");
            _producerId = config.GroupId;
            _producer = ONSFactory.getInstance().createProducer(_config.GetFactoryProperty());
            //默认启动
            Start();
        }

        public void Start()
        {
            _producer.start();
            _logger.Info($"producerId:{_producerId}-BaseProducer Start");
        }

        public void Shutdown()
        {
            _producer.shutdown();
            _logger.Info($"producerId:{_producerId}-BaseProducer Shutdown");
        }

        public SendResultONS SendMessage(Message message)
        {
            SendResultONS res = null;
            try
            {
                if (message.getStartDeliverTime() > 0)
                {
                    _logger.Info($"ts：{message.getStartDeliverTime()}");
                }

                _logger.Debug($"Pre SendMessage-MessageId:{message.getMsgID()}");
                res = _producer.send(message.ConvertToUtf8());
                if (res != null && !string.IsNullOrWhiteSpace(res.getMessageId()))
                {
                    _logger.Info($"ProducerId:{_producerId}-Topic:{message.getTopic()}-Tag:{message.getTag()}-SendMessage Success-MessageId:{res.getMessageId()}");
                }
            }
            catch (Exception e)
            {
                _logger.Error($"ProducerId:{_producerId}-SendMessage Error", e);
                throw;
            }

            return res;
        }

        /// <summary>
        /// 对于普通消息而言shardingKey无意义，建议调用SendMessage(Message message)方法
        /// </summary>
        /// <param name="message"></param>
        /// <param name="shardingKey"></param>
        /// <returns></returns>
        public SendResultONS SendMessage(Message message, string shardingKey)
        {
            _logger.Warn("对于普通消息而言shardingKey无意义，建议调用SendMessage(Message message)方法");
            return SendMessage(message);
        }

        public void SendOneway(Message message)
        {
            try
            {
                _producer.sendOneway(message.ConvertToUtf8());
                _logger.Info($"ProducerId:{_producerId}-Topic:{message.getTopic()}-SendOneway Success");
            }
            catch (Exception e)
            {
                _logger.Error($"ProducerId:{_producerId}-Topic:{message.getTopic()}-SendOneway Error", e);
                throw;
            }
        }

        public void Dispose()
        {
            _logger.Info("BaseProducer-Dispose");
            GC.SuppressFinalize(this);
        }

        /// <summary>
        /// 异步发送
        /// </summary>
        /// <param name="message"></param>
        /// <param name="sendCallback"></param>
        public void SendAsync(Message message, SendCallback sendCallback)
        {
            Func<Message, SendResultONS> func = i =>
            {
                //模拟exception
                //throw new Exception("模拟一个发送消息过程中的异常");
                return _producer.send(message.ConvertToUtf8());
            };
            SendResultONS result = null;
            func.BeginInvoke(message,
                //回调
                i =>
                {
                    if (i == null) return;
                    try
                    {
                        result = func.EndInvoke(i);
                        if (result == null || string.IsNullOrWhiteSpace(result.getMessageId())) return;
                        _logger.Info($"ProducerId:{_producerId}-Topic:{message.getTopic()}-AsyncSendMessage Success,MessageId:{result.getMessageId()}");
                        //成功的回调
                        sendCallback.OnSuccess?.Invoke(result);
                    }
                    catch (Exception ex)
                    {
                        _logger.Error($"ProducerId:{_producerId}-Topic:{message.getTopic()}-AsyncSendMessage Error:{ex.Message}", ex);
                        var on = new OnExceptionContext
                        {
                            Topic = message.getTopic(),
                            MessageId = string.IsNullOrWhiteSpace(message.getMsgID())
                                ? result?.getMessageId()
                                : string.Empty,
                            Exception = ex
                        };
                        //出现异常的回调
                        sendCallback.OnException?.Invoke(on);
                    }
                }, func);
        }
    }
}