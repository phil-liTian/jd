using Mc.Tuan.Util;

namespace Mc.Tuan.TaskLib
{
    public class MQLog : Raven.Message.RabbitMQ.Abstract.ILog
    {
        Log log = new Log("MQLog");
        public void LogDebug(string info, object dataObj)
        {
            log.Debug("{0},{1}", info, dataObj);
        }

        public void LogError(string errorMessage, Exception ex, object dataObj)
        {
            log.Error("{0},{1},{2}", errorMessage, dataObj, ex);
        }
    }
}
