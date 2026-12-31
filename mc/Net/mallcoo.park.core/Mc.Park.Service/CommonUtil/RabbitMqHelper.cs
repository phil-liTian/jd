using Mc.Park.Entity;
using Mc.Park.Service.Repository;
using Raven.Message.RabbitMQ.Abstract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service
{
    /// <summary>
    /// 订阅消息 
    /// 引用Raven.Message.RabbitMQ.dll
    /// 各项目（service:Service.HostConsole,Service.HostCore,Service.HostWinS  api:Api.HostConsole,Api.HostCore,Api.HostWinS）升级RabbitMQ.Client 3.6.0->3.6.5，MsgPack.Cli 0.6.7->0.9.1
    /// webConfig配置RabbitMQ_Connection节点
    /// Log测试完成上线后可以拿掉
    /// </summary>
    public class RabbitMqHelper
    {
        private static IRabbitClient rabbitClient = null;
        private static object objLock = new object();
        public static IRabbitClient RabbitClient
        {
            get
            {
                if(rabbitClient == null)
                {
                    lock(objLock)
                    {
                        if (rabbitClient == null)
                        {
                            //rabbitClient = Raven.Message.RabbitMQ.ClientFactory.Create(new Raven.Message.RabbitMQ.Configuration.ClientConfiguration
                            //{
                            //    Uri = ConfigUtil.RabbitMQ_Connection,
                            //    Name = "rabbit",
                            //    SerializerType = Raven.Serializer.SerializerType.NewtonsoftJson
                            //}, new Log());
                            rabbitClient = Raven.Message.RabbitMQ.ClientFactory.Create(new Raven.Message.RabbitMQ.Configuration.ClientConfiguration
                            {
                                Uri = ConfigUtil.RabbitMQ_Connection,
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
            //Console.WriteLine("LogDebug：{0}", info);
            var parkFeeOrder = new ParkFeeOrder();
            parkFeeOrder.MallID = 1;
            parkFeeOrder.Memo = info + "|" + dataObj != null ? Newtonsoft.Json.JsonConvert.SerializeObject(dataObj) : "";
            ParkFeeOrderLog log = new Entity.ParkFeeOrderLog(parkFeeOrder, "LogDebug|" + parkFeeOrder.Memo);
            RepositoryContainer.Resolve<ParkFeeOrderLogRepo>().InsertAsync(log);
        }

        public void LogError(string errorMessage, Exception ex, object dataObj)
        {
            //Console.WriteLine("LogError：{0}", errorMessage);
            //Console.WriteLine(ex);

            var parkFeeOrder = new ParkFeeOrder();
            parkFeeOrder.MallID = 1;
            parkFeeOrder.Memo = errorMessage + "|" + ex.Message + "|" + dataObj!=null?Newtonsoft.Json.JsonConvert.SerializeObject(dataObj):"";
            ParkFeeOrderLog log = new Entity.ParkFeeOrderLog(parkFeeOrder, "LogError|" + parkFeeOrder.Memo);
            RepositoryContainer.Resolve<ParkFeeOrderLogRepo>().InsertAsync(log);
        }
    }

}
