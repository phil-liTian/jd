using Mc.MPUserIdentity.AuthService.HostCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MPUserIdentity.AuthService.HostConsole
{
    class Program
    {
        static void Main(string[] args)
        {
            var host = "http://localhost:10876/";
            using (Microsoft.Owin.Hosting.WebApp.Start<Startup>(host))
            {
                Console.WriteLine("host:{0}", host);
                Console.WriteLine("Press [enter] to quit...");
                Console.ReadLine();
            }
        }
    }
}
