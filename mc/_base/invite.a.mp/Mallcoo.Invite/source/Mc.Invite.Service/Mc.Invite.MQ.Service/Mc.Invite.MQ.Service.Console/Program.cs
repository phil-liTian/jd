//using Raven.Rpc.HttpProtocol.Tracing;
using Mc.Invite.MQ.Service.Job;
using Mc.Invite.MQ.Service.Util;
using Quartz;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using Raven.Rpc.HttpProtocol.Tracing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Invite.MQ.Service.Console
{
    class Program
    {
        static List<IScheduler> schedulers = new List<IScheduler>();
        static void Main(string[] args)
        {
            ServiceConfig.Init();
            
            MQ.Service.Job.OpenOrBindingMallCard.GetInstance.Start().GetAwaiter().GetResult();


            System.Console.WriteLine("Press [enter] to quit...");
            System.Console.ReadLine();
        }
    }
}
