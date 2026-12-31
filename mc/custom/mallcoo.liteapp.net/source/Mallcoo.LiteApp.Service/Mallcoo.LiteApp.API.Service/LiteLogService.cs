using Mallcoo.LiteApp.Business;
using Mallcoo.LiteApp.Business.Ioc;
using Mallcoo.LiteApp.Service.Repository;
using Microsoft.Extensions.DependencyInjection;

namespace Mallcoo.LiteApp.API.Service
{
    [DependencyIoc(typeof(LiteLogService))]
    public class LiteLogService : ILitelog
    {
        private LiteLogRepository logRep = GlobalAppContext.ServiceProvider.GetRequiredService<LiteLogRepository>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="message"></param>
        /// <param name="type"></param>
        /// <param name="source"></param>
        public void LogError(object message, string type, string source)
        {
            Log(message, source, type);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="message"></param>
        /// <param name="type"></param>
        /// <param name="source"></param>
        public void LogInfo(object message, string type, string source)
        {
            Log(message, source, type);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="logMessage"></param>
        /// <param name="source"></param>
        /// <param name="type"></param>
        private void Log(object logMessage, string source, string type)
        {
            logRep.InsertAsync(new Entity.LiteLog()
            {
                LogMessage = logMessage,
                LogSource = source,
                LogType = type,
                UpdateTime = DateTime.Now
            });
        }
    }
}
