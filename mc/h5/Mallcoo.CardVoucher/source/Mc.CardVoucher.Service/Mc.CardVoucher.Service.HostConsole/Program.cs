using Mc.CardVoucher.Service.HostCore.Owin;
using Mc.UniqueCode.Client;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.Service.HostConsole
{
    class Program
    {
        static void Main(string[] args)
        {
            var host = "http://192.168.2.135:9092/";
            using (Microsoft.Owin.Hosting.WebApp.Start<Startup>(host))
            {
                Console.WriteLine("host:" + host);
                Console.ReadLine();
            }
        }
    }
}
