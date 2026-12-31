using Mc.Promotion.TaskCore.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.TaskWorkerService
{
    /// <summary>
    /// 活动报名有问题的单据处理
    /// </summary>
    public class PromotionSignHandle : BackgroundService
    {
        #region 构造
        private PromotionSignTaskService promotionSignTaskService;
        private Timer _timer;
        public PromotionSignHandle(PromotionSignTaskService promotionSignTaskService)
        {
            this.promotionSignTaskService = promotionSignTaskService;
        }
        #endregion

        private async void DoWork(object state)
        {
            await promotionSignTaskService.Execute();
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
            _timer?.Change(Timeout.Infinite, 0);
            return Task.CompletedTask;
        }
    }
}
