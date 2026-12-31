using Mc.Gift.ClientApp.API.HostCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Gift.ClientApp.API.HostConsole
{
    class Program
    {
        static void Main(string[] args)
        {
            var host = "http://localhost:8377/";
            using (Microsoft.Owin.Hosting.WebApp.Start<Startup>(host))
            {
                Console.WriteLine("host:{0}", host);
                Console.WriteLine("Press [enter] to quit...");
                Console.ReadLine();
            }
        }
    }
}
