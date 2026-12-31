//using Raven.Rpc.HttpProtocol.Tracing;
using Mc.Invite.MQ.Service.Util;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.ServiceProcess;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Invite.MQ.Service
{
    static class Program
    {
        /// <summary>
        /// 应用程序的主入口点。
        /// </summary>
        static void Main()
        {
            
            ServiceBase[] ServicesToRun;
            ServicesToRun = new ServiceBase[]
            {
                new MainService()
            };
            ServiceConfig.Init();
            ServiceBase.Run(ServicesToRun);
        }
    }
}
