using Mc.Promotion.TaskCore.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.TaskWorkerService.PromotionTask
{
    /// <summary>
    /// 查询支付结果任务
    /// </summary>
    public class ActNotifyTaskHandle : BackgroundService
    {
        #region 构造
        private ActNotifyTaskService actNotifyTaskService;
        private Timer _timer;
        public ActNotifyTaskHandle(ActNotifyTaskService actNotifyTaskService)
        {
            this.actNotifyTaskService = actNotifyTaskService;
        }
        #endregion

        private async void DoWork(object state)
        {
            await actNotifyTaskService.Execute();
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
