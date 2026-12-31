using System;
using Mallcoo.Aliyun.OnsMq.Core.SDK;

namespace Mallcoo.Aliyun.OnsMq.Core.Server
{
    /// <summary>
    /// 用于异步发送消息的回调
    /// </summary>
    public class SendCallback
    {
        /**
         * 发送成功回调的方法.
         * @param sendResult 发送结果
         */
        public Action<SendResultONS> OnSuccess;

        /**
         * 发送失败回调方法.
         * @param context 失败上下文.
         */
        public Action<OnExceptionContext> OnException;
    }
}