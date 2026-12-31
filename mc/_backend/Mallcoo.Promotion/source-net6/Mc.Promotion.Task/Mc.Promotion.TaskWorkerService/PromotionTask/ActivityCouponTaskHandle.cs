using Mc.Promotion.TaskCore.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.TaskWorkerService.PromotionTask
{
    /// <summary>
    /// 获取券核销方
    /// </summary>
    public class ActivityCouponTaskHandle : BackgroundService
    {
        #region 构造
        private readonly ILogger<Worker> _logger;
        private ActivityCouponTaskService activityAutoRefundService;
        private Timer _timer;
        public ActivityCouponTaskHandle(ActivityCouponTaskService activityAutoRefundService, ILogger<Worker> logger)
        {
            this.activityAutoRefundService = activityAutoRefundService;
            _logger = logger;
        }
        #endregion

        private void DoWork(object state)
        {
            //_logger.LogInformation("ActivityAutoRefundHost_DoWork 1");
            Task.Run(async () => await activityAutoRefundService.Execute());
            //_logger.LogInformation("ActivityAutoRefundHost_DoWork 2");
        }

        protected async override Task ExecuteAsync(CancellationToken stoppingToken)
        {
        }


        public override Task StartAsync(CancellationToken cancellationToken)
        {
            _timer = new Timer(DoWork, null, TimeSpan.Zero, TimeSpan.FromSeconds(2));
            return Task.CompletedTask;
        }

        public override Task StopAsync(CancellationToken cancellationToken)
        {
            //return base.StopAsync(cancellationToken);
            _timer?.Change(Timeout.Infinite, 0);
            return Task.CompletedTask;
        }
    }
}
