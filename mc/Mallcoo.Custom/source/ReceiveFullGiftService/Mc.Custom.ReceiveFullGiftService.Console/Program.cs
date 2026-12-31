using Mc.Custom.ReceiveFullGiftService.Business;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ReceiveFullGiftService.Console
{
    class Program
    {
        static void Main(string[] args)
        {
            System.Console.WriteLine("Start");
            Mc.Custom.ReceiveFullGiftService.Configs.ServiceConfig.Init();
            System.Console.WriteLine(ReceiveFullGiftBusiness.BuildData(10307, new DateTime(2016, 1, 1), DateTime.Now).Result);
            System.Console.WriteLine(ReceiveFullGiftBusiness.BuildData2(10307, new DateTime(2016, 1, 1), DateTime.Now).Result);
            System.Console.WriteLine(ReceiveFullGiftBusiness.BuildData3(10307, new DateTime(2016, 1, 1), DateTime.Now).Result);
            //System.Console.Write(ReceiveFullGiftBusiness.BuildData4(10296, new DateTime(2016, 1, 1)).Result);
            System.Console.WriteLine(ReceiveFullGiftBusiness.BuildData5(10307, new DateTime(2016, 1, 1)).Result);
            System.Console.WriteLine(ReceiveFullGiftBusiness.BuildData6(10307, new DateTime(2016, 1, 1), DateTime.Now).Result);
            System.Console.WriteLine("End");
            System.Console.ReadLine();
        }
    }
}
