using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.ServiceProcess;
using System.Text;
using System.Threading.Tasks;

using Mc.Mall.Service.TaskService.PromotionTask;
using Mc.Mall.Service.TaskService.ShopPGTask;
using Mc.Mall.Service.TaskService.BonusTask;
using Mc.Mall.Service.TaskService.MaintenanceTask;

namespace Mc.Mall.PromotionService.HostWinS
{
    public partial class Service1 : ServiceBase
    {
        //string tracePath = System.AppDomain.CurrentDomain.BaseDirectory + "trace.log";
        public Service1()
        {
            InitializeComponent();
        }

        protected override void OnStart(string[] args)
        {
            //预生产访问的是生产数据库，可能导致数据有问题，所以在预生产中不执行此服务
            if (System.Configuration.ConfigurationManager.AppSettings["EnvironmentType"] == "1")
            {
                return;
            }

            #region 新版任务
            //退金额、退积分、退库存
            //ActivityHandle.GetInstance.Run();
            //发券
            ActivitySendCouponHandle.GetInstance.Run();

            //过期退
            //ActivityOrderExpireTaskHandle.GetInstance.Run();
            //自动不通过
            //ActivityNotPassHandle.GetInstance.Run();

            //导出报名记录
            ActivitySignHandel.GetInstance.Run();

            //开始监听券核销队列
            //ActivityConsumeMQ.GetInstance.Run();
            #endregion

            #region 维保
            //MaintenanceHandle.GetInstance.Run();
            #endregion

            //PromotionHandle.GetInstance.Run();
            //ShopPGHandle.GetInstance.Run();
            //PAAutoCheckHandle.GetInstance.Run();
            ////ActivityConsumedHandle.GetInstance.Run();
            //PromotionSignHandle.GetInstance.Run();
            //BonusReturnHandle.GetInstance.Run();

        }

        protected override void OnStop()
        {
            //预生产访问的是生产数据库，可能导致数据有问题，所以在预生产中不执行此服务
            if (System.Configuration.ConfigurationManager.AppSettings["EnvironmentType"] == "1")
            {
                return;
            }

            #region 新版任务
            //退金额、退积分、退库存
            //ActivityHandle.GetInstance.Stop();
            //发券
            ActivitySendCouponHandle.GetInstance.Stop();
            //过期退
            //ActivityOrderExpireTaskHandle.GetInstance.Stop();
            //自动不通过
            //ActivityNotPassHandle.GetInstance.Stop();

            //导出报名记录
            ActivitySignHandel.GetInstance.Stop();


            //停止监听券核销队列
            //ActivityConsumeMQ.GetInstance.Stop();
            #endregion

            #region 维保
            //MaintenanceHandle.GetInstance.Stop();
            #endregion

            //PromotionHandle.GetInstance.Stop();
            //订单任务

            //ShopPGHandle.GetInstance.Stop();
            //自动审核不通过 
            //PAAutoCheckHandle.GetInstance.Stop();
            //活动报名签到
            //ActivityConsumedHandle.GetInstance.Stop();
            //有问题报名记录处理
            //PromotionSignHandle.GetInstance.Stop();
            //退还积分
            //BonusReturnHandle.GetInstance.Stop();


        }

        public void Start(string[] args)
        {
            this.OnStart(args);
        }
    }
}
