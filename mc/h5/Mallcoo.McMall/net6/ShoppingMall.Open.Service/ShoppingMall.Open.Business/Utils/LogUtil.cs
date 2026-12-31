using Mallcoo.Extensions;
using NLog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Open.Business.Utils
{
    public class LogUtil
    {


        private static Lazy<LogUtil> _instance = new Lazy<LogUtil>(() => new LogUtil());
        public static LogUtil GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        private Logger _logger = NLogFactory.Instance;
        private LogUtil()
        {
            
        }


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
