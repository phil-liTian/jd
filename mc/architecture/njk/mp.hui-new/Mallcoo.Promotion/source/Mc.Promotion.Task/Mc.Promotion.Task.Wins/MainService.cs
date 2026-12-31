using Mc.Promotion.Task.Core.BonusTask;
using Mc.Promotion.Task.Service.MaintenanceTask;
using Mc.Promotion.Task.Service.PromotionTask;
using Mc.Promotion.Task.Service.ShopPGTask;
using System.ServiceProcess;

namespace Mc.Promotion.Task.Wins
{
    partial class MainService : ServiceBase
    {
        public MainService()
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
            // TODO: 在此处添加代码以启动服务。

            ////启动测试的定时任务
            //TestHandle.GetInstance.Run();

            #region 新版任务
            //退金额、退积分、退库存
            ActivityHandle.GetInstance.Run();
            //发券
            ActivitySendCouponHandle.GetInstance.Run();
            //过期退
            ActivityOrderExpireTaskHandle.GetInstance.Run();
            //自动不通过
            ActivityNotPassHandle.GetInstance.Run();

            //导出报名记录
            ActivitySignHandel.GetInstance.Run();

            //开始监听券核销队列
            ActivityConsumeMQ.GetInstance.Run();
            #endregion

            #region 维保
            MaintenanceHandle.GetInstance.Run();
            #endregion

            PromotionHandle.GetInstance.Run();
            ShopPGHandle.GetInstance.Run();
            PAAutoCheckHandle.GetInstance.Run();
            PromotionSignHandle.GetInstance.Run();
            // 未找到相关的数据入口
            //BonusReturnHandle.GetInstance.Run();

            // 导出优惠领取记录
            PromotionReceiveHandel.GetInstance.Run();
            // 手动退款
            ActivityRefundHandle.GetInstance.Run();
            // 自动退款
            ActivityAutoRefundHandle.GetInstance.Run();
            // 活动订单导出
            ActivityOrderExportHandle.GetInstance.Run();
            // 活动消息提醒
            ActivityRemindHandle.GetInstance.Run();
            // 定制任务
            CustomizedRefundHandel.GetInstance.Run();
        }

        protected override void OnStop()
        {
            // TODO: 在此处添加代码以执行停止服务所需的关闭操作。

            ////关闭测试的定时任务
            //TestHandle.GetInstance.Stop();

            //预生产访问的是生产数据库，可能导致数据有问题，所以在预生产中不执行此服务
            if (System.Configuration.ConfigurationManager.AppSettings["EnvironmentType"] == "1")
            {
                return;
            }

            #region 新版任务
            //退金额、退积分、退库存
            ActivityHandle.GetInstance.Stop();
            //发券
            ActivitySendCouponHandle.GetInstance.Stop();
            //过期退
            ActivityOrderExpireTaskHandle.GetInstance.Stop();
            //自动不通过
            ActivityNotPassHandle.GetInstance.Stop();

            //导出报名记录
            ActivitySignHandel.GetInstance.Stop();


            //停止监听券核销队列
            ActivityConsumeMQ.GetInstance.Stop();
            #endregion

            #region 维保
            MaintenanceHandle.GetInstance.Stop();
            #endregion

            PromotionHandle.GetInstance.Stop();
            //订单任务

            ShopPGHandle.GetInstance.Stop();
            //自动审核不通过 
            PAAutoCheckHandle.GetInstance.Stop();

            //有问题报名记录处理
            PromotionSignHandle.GetInstance.Stop();
            //退还积分
            // 未找到相关的数据入口
            //BonusReturnHandle.GetInstance.Stop();


            // 导出优惠领取记录
            PromotionReceiveHandel.GetInstance.Stop();
            // 手动退款
            ActivityRefundHandle.GetInstance.Stop();
            // 自动退款
            ActivityAutoRefundHandle.GetInstance.Stop();
            // 活动订单导出
            ActivityOrderExportHandle.GetInstance.Stop();
            // 活动消息提醒
            ActivityRemindHandle.GetInstance.Stop();
            // 定制任务
            CustomizedRefundHandel.GetInstance.Stop();
        }

        public void Start(string[] args)
        {
            this.OnStart(args);
        }

        public void Stop()
        {
            this.OnStop();
        }
    }
}
