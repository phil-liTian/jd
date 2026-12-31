using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.PromotionService.HostConsole
{
    class Program
    {
        static void Main(string[] args)
        {
            Mc.Log.Log4Helper.Init();

            //Service.TaskService.PromotionTask.PromotionHandle.GetInstance.Run();

            //Mc.Mall.Service.PromotionService.UpdatePromotionData().Wait();

            //商户与团购和优惠的关系处理服务
            //Service.TaskService.ShopPGTask.ShopPGHandle.GetInstance.Run();

            //活动报名自动审核不通过
            //Service.TaskService.PromotionTask.PAAutoCheckHandle.GetInstance.Run();

            //活动报名自动更新是否已核销
            //Service.TaskService.PromotionTask.ActivityConsumedHandle.GetInstance.Run();

            //活动报名有问题的单子处理
            //Service.TaskService.PromotionTask.PromotionSignHandle.GetInstance.Run();

            //退还积分任务处理
            //Service.TaskService.BonusTask.BonusReturnHandle.GetInstance.Run();

            //导出报名记录
            //Service.TaskService.PromotionTask.ActivitySignHandel.GetInstance.Run();

            Service.TaskService.MaintenanceTask.MaintenanceHandle.GetInstance.Run();

            Console.WriteLine("Program is start");

            Console.Read();


        }
    }
}
