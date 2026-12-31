using System;

namespace Mallcoo.Aliyun.OnsMq.Core.Server
{
    /// <summary>
    /// 发送消息异常上下文
    /// </summary>
    public class OnExceptionContext
    {
        /**
         * 消息ID
         */
        private String messageId;

        /**
         * 消息主题
         */
        private String topic;

        /**
         * 异常对象, 包含详细的栈信息
         */
        private Exception exception;

        public string MessageId
        {
            get => messageId;
            set => messageId = value;
        }

        public string Topic
        {
            get => topic;
            set => topic = value;
        }

        public Exception Exception
        {
            get => exception;
            set => exception = value;
        }
    }
}