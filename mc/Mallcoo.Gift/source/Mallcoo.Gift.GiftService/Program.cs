using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceProcess;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.Gift.GiftService
{
    static class Program
    {
        /// <summary>
        /// 应用程序的主入口点。
        /// </summary>
        static void Main()
        {

            //ExchangeTimeoutJob job = new ExchangeTimeoutJob();
            //job.Execute(null);
            ServiceBase[] ServicesToRun;
            ServicesToRun = new ServiceBase[]
            {
                new GiftService()
            };
            ServiceConfig.Init();
            ServiceBase.Run(ServicesToRun);
        }
    }
}
