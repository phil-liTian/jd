using Mallcoo.Extensions;
using Microsoft.Extensions.Logging;
using NLog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.Taskz.Service
{
    /// <summary>
    /// Nlog 日志
    /// </summary>
    public class LogUtil
    {

        private static readonly Lazy<LogUtil> _lazy = new Lazy<LogUtil>(() => { return new LogUtil(); });
        public static LogUtil GetInstance
        {
            get
            {
                return _lazy.Value;
            }
        }
        private LogUtil() { }

        private Logger _logger = NLogFactory.Instance;

       

        public string GetTraceId()
        {
            string traceId = "";
            try
            {
                traceId = Raven.Rpc.Tracing.Helpers.TracingHelper.TraceId;
            }
            catch (Exception ex)
            {

            }

            if (string.IsNullOrEmpty(traceId))
            {
                traceId = Guid.NewGuid().ToString("n");
            }
            return traceId;
        }

        public void LogInfo(string message, string traceId = "")
        {

            _logger.AddTraceID(traceId).Info(message);
        }

        public void LogDebug(string message, string traceId = "")
        {
            _logger.AddTraceID(traceId).Debug(message);
        }

        public void LogError(string message, Exception ex, string traceId = "")
        {
            if (ex != null)
            {
                message += "\r\n" + ex.StackTrace;
                if (ex.InnerException != null)
                {
                    message += "\r\n内部错误：" + ex.InnerException.Message + "\r\n" + ex.InnerException.StackTrace;
                }
            }
            _logger.AddTraceID(traceId).Error(message);
        }

        public void LogError(string message, string traceId = "")
        {
            _logger.AddTraceID(traceId).Error(message);
        }


    }
}
