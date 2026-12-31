using System;

namespace Mallcoo.Aliyun.OnsMq.Core.Helper
{
    public interface ILog
    {
        /// <summary>
        /// 日志级别
        /// </summary>
        ILogLevel Level { get; set; }
        
        void Trace(string message);

        void Debug(string message);

        void Info(string message);

        void Warn(string message);

        void Error(string message, Exception ex);

        void Fatal(string message);
    }
}