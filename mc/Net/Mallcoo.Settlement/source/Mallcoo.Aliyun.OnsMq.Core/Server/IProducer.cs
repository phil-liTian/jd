using System;
using Mallcoo.Aliyun.OnsMq.Core.SDK;

namespace Mallcoo.Aliyun.OnsMq.Core.Server
{
    /// <summary>
    /// 消息生产者接口
    /// </summary>
    public interface IProducer : IControllable, IDisposable
    {
        /**
         * 同步发送消息，只要不抛异常就表示成功
         *
         * @param message 要发送的消息对象
         * @return 发送结果，含消息Id, 消息主题
         */
        SendResultONS SendMessage(Message message);

        /// <summary>
        /// 顺序消息生产者 发送消息
        /// </summary>
        /// <param name="message">消息</param>
        /// <param name="shardingKey">分区key</param>
        /// <returns></returns>
        SendResultONS SendMessage(Message message, string shardingKey);

        /**
         * 发送消息，Oneway形式，服务器不应答，无法保证消息是否成功到达服务器
         *
         * @param message 要发送的消息
         */
        void SendOneway(Message message);

        /**
         * 发送消息，异步Callback形式
         *
         * @param message 要发送的消息
         * @param sendCallback 发送完成要执行的回调函数
         */
        void SendAsync(Message message, SendCallback sendCallback);
    }
}