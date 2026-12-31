using System;
using NLog;

namespace Mallcoo.Aliyun.OnsMq.Core.Helper
{
    /// <summary>
    /// 静态代理
    /// </summary>
    public class LoggerProxy : ILog
    {
        /// <summary>
        /// 外部日志实现
        /// </summary>
        private ILog _log;

        /// <summary>
        /// Nlog 组件日志
        /// </summary>
        private ILogger _logger;

        public LoggerProxy(ILog log, ILogger logger)
        {
            _log = log;
            _logger = logger;
        }

        /// <summary>
        /// 默认级别
        /// </summary>
        public ILogLevel Level { get; set; } = ILogLevel.Error;

        public void Trace(string message)
        {
            if (Level > ILogLevel.Trace) return;
            _log?.Trace(message);
            _logger?.Trace(message);
        }

        public void Debug(string message)
        {
            if (Level > ILogLevel.Debug) return;
            _log?.Debug(message);
            _logger?.Debug(message);
        }

        public void Info(string message)
        {
            if (Level > ILogLevel.Info) return;
            _log?.Info(message);
            _logger?.Info(message);
        }

        public void Warn(string message)
        {
            if (Level > ILogLevel.Warn) return;
            _log?.Warn(message);
            _logger?.Warn(message);
        }

        public void Error(string message, Exception ex)
        {
            if (Level > ILogLevel.Error) return;
            _log?.Error(message, ex);
            _logger?.Error(ex, message);
        }

        public void Fatal(string message)
        {
            if (Level > ILogLevel.Fatal) return;
            _log?.Fatal(message);
            _logger?.Fatal(message);
        }
    }
}