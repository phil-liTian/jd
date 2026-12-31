using Mallcoo.Extensions;
using NLog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.TaskService.Core
{
    /// <summary>
    /// Nlog 日志
    /// </summary>
    public class Loger
    {
        private static readonly Lazy<Loger> _lazy = new Lazy<Loger>(() => { return new Loger(); });
        public static Loger GetInstance
        {
            get
            {
                return _lazy.Value;
            }
        }
        private Loger() { }

        private Logger _logger = NLogFactory.Instance;

        public string GetTraceId()
        {
            string traceId = "";
            try
            {
                traceId = Raven.Rpc.Tracing.Helpers.TracingHelper.TraceId;
            }
            catch
            {

            }

            if (string.IsNullOrEmpty(traceId))
            {
                traceId = Guid.NewGuid().ToString("n");
            }
            return traceId;
        }
        public void LogInfo(string message)
        {

            _logger.AddTraceID(GetTraceId()).Info(message);
        }

        public void LogDebug(string message)
        {
            _logger.AddTraceID(GetTraceId()).Debug(message);
        }

        public void LogError(string message, Exception ex)
        {
            if (ex != null)
            {
                message += "\r\n" + ex.StackTrace;
                if (ex.InnerException != null)
                {
                    message += "\r\n内部错误：" + ex.InnerException.Message + "\r\n" + ex.InnerException.StackTrace;
                }
            }
            _logger.AddTraceID(GetTraceId()).Error(message);
        }

        public void LogError(string message)
        {
            _logger.AddTraceID(GetTraceId()).Error(message);
        }
    }
}
