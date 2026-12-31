using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ConsumeCoupon.Service.Console
{
    class Program
    {
        static void Main(string[] args)
        {
            //new MainService().Start(args);
            Mc.Custom.ConsumeCoupon.Service.Util.ServiceConfig.Init();
            //new Job.CDRHComsumeCouponExJob().Execute(null);
            //Job.CDRHComsumeCouponJob.ReflushCDRHConsume(10296, new DateTime(2020,06,01), new DateTime(2020,07,01)).Wait();
            //for (int i = 11400; i < 12284; i++)
            //{
            //    Job.CDRHComsumeCouponJob.BuildCDRHConsume(i, new DateTime(2022, 01, 01), new DateTime(2022, 12, 31)).Wait();
            //}
            //Job.CDRHComsumeCouponJob.BuildCDRHConsume(10232, new DateTime(2022, 12, 22), new DateTime(2022, 12, 23)).Wait();
            Job.CDRHComsumeCouponJob.BuildConsumeSendCouponData(10232, new DateTime(2022, 12, 22), new DateTime(2022, 12, 23)).Wait();

            //new Job.CDRHComsumeCouponJob().Execute(null);
            System.Console.WriteLine("Press [enter] to quit...");
            System.Console.ReadLine();
        }
    }
}
