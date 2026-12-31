using System;
using NLog;

namespace Mallcoo.Aliyun.OnsMq.Core.Helper
{
    public class ClientHelper
    {
        /// <summary>
        /// 外部日志
        /// </summary>
        private static ILog _log;

        /// <summary>
        /// 内置日志
        /// </summary>
        //private static ILogger _logger;

        private static ILogLevel _level;

        /// 注册日志
        /// </summary>
        /// <param name="level"></param>
        public static void RegisterLog(ILog log = null, ILogLevel level = ILogLevel.Error)
        {
            _log = log;
            _level = level;
            if (_log != null)
            {
                _log.Level = level;
            }

            var config = new NLog.Config.LoggingConfiguration();
            var logfile = new NLog.Targets.FileTarget("logfile")
            {
                FileName = "logs/Mallcoo.Aliyun.OnsMq/${shortdate}.log",
                Layout = "${longdate}|${level:uppercase=true}|${logger}|${threadid}|${message}|${exception:format=tostring}"
            };
            var logconsole = new NLog.Targets.ConsoleTarget("logconsole")
            {
                Layout = "${longdate}|${level:uppercase=true}|${logger}|${threadid}|${message}|${exception:format=tostring}"
            };

            LogLevel nLogLevel;
            switch (level)
            {
                case ILogLevel.Info:
                    nLogLevel = LogLevel.Info;
                    break;
                case ILogLevel.Error:
                    nLogLevel = LogLevel.Error;
                    break;
                default:
                    nLogLevel = LogLevel.Error;
                    break;
            }

            config.AddRule(nLogLevel, LogLevel.Fatal, logconsole);
            config.AddRule(nLogLevel, LogLevel.Fatal, logfile);
            LogManager.Configuration = config;
        }

        /// <summary>
        /// 获取日志代理类
        /// </summary>
        /// <returns></returns>
        public static LoggerProxy GetLoggerProxy(ILogger iLogger)
        {
            LoggerProxy loggerProxy = new LoggerProxy(_log, iLogger);
            loggerProxy.Level = _level;
            return loggerProxy;
        }

        /// <summary>
        /// 获取内置Nlog日志
        /// </summary>
        /// <returns></returns>
        [Obsolete]
        private static ILogger GetNLogger()
        {
            return LogManager.GetLogger("Mallcoo_OnsMq");
        }
    }
}