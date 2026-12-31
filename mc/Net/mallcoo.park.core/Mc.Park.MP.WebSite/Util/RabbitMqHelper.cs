using Mc.Park.Entity;
using Raven.Message.RabbitMQ.Abstract;

namespace Mc.Park.MP.WebSite.Util
{
    public class RabbitMqHelper
    {
        private static IRabbitClient rabbitClient = null;
        private static object objLock = new object();
        public static IRabbitClient RabbitClient
        {
            get
            {
                if (rabbitClient == null)
                {
                    lock (objLock)
                    {
                        if (rabbitClient == null)
                        {
                            rabbitClient = Raven.Message.RabbitMQ.ClientFactory.Create(new Raven.Message.RabbitMQ.Configuration.ClientConfiguration
                            {
                                Uri = WebConfig.RabbitMQ_Connection,
                                Name = "rabbit",
                                SerializerType = Raven.Serializer.SerializerType.NewtonsoftJson
                            });

                        }
                    }
                }
                return rabbitClient;
            }
        }

        private RabbitMqHelper() { }
    }

    public class Log : ILog
    {
        public void LogDebug(string info, object dataObj)
        {
            Console.WriteLine("LogDebug：{0}", info);
        }

        public void LogError(string errorMessage, Exception ex, object dataObj)
        {
            Console.WriteLine("LogError：{0}", errorMessage);
            Console.WriteLine(ex);
        }
    }
}
