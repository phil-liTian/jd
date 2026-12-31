using Mallcoo.Extensions;
using NLog;
using System;

namespace Mc.CatCoupon.Util
{
    public class Log
    {

        private static ILogger _logger = NLogFactory.Instance;

        // 仅输出到控制台的进度日志通道（NLog 规则中该 logger 只写 console，不落文件）
        private static readonly ILogger _consoleLogger = LogManager.GetLogger("RefreshProgress");


        public static void Info(string messageFormat, params object[] pars)
        {
            if (pars != null && pars.Length > 0)
            {
                _logger.Info(messageFormat, pars);
            }
            else
            {
                _logger.Info(messageFormat);
            }
        }

        public static void Error(Exception ex)
        {
            _logger.Error(ex);
        }

        public void Error(Exception ex, string message)
        {
            _logger.Error(ex, message);
        }


        public static void Error(string messageFormat, params object[] pars)
        {
            if (pars != null && pars.Length > 0)
            {
                _logger.Error(messageFormat, pars);
            }
            else
            {
                _logger.Error(messageFormat);
            }

        }

        public static void Debug(string messageFormat, params object[] pars)
        {
            if (pars != null && pars.Length > 0)
            {
                _logger.Debug(messageFormat, pars);
            }
            else
            {
                _logger.Debug(messageFormat);
            }
        }

        /// <summary>
        /// 警告（落文件 + 控制台）
        /// </summary>
        public static void Warn(string messageFormat, params object[] pars)
        {
            if (pars != null && pars.Length > 0)
            {
                _logger.Warn(messageFormat, pars);
            }
            else
            {
                _logger.Warn(messageFormat);
            }
        }

        /// <summary>
        /// 进度日志（仅控制台，不落文件，用于分页/高频输出）
        /// </summary>
        public static void Console(string messageFormat, params object[] pars)
        {
            if (pars != null && pars.Length > 0)
            {
                _consoleLogger.Info(messageFormat, pars);
            }
            else
            {
                _consoleLogger.Info(messageFormat);
            }
        }
    }
}
