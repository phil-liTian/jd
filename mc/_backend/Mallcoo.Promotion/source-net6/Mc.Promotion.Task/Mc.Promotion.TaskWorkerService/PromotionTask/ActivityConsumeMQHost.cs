using Mc.Promotion.TaskCore.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.TaskWorkerService
{
    /// <summary>
    /// 开始监听券核销队列
    /// </summary>
    public class ActivityConsumeMQHost : BackgroundService
    {
        #region 构造
        private ActivityConsumeMQService activityConsumeMQService;
        private Timer _timer;
        public ActivityConsumeMQHost(ActivityConsumeMQService activityConsumeMQService)
        {
            this.activityConsumeMQService = activityConsumeMQService;
        }
        private void DoWork(object state)
        {
            activityConsumeMQService.SubScribeRuleEngine();
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            
        }
        #endregion

        public override Task StartAsync(CancellationToken cancellationToken)
        {
            //_timer = new Timer(DoWork, null, TimeSpan.Zero, TimeSpan.FromSeconds(2));
            return Task.CompletedTask;
        }

        public override Task StopAsync(CancellationToken cancellationToken)
        {
            _timer?.Change(Timeout.Infinite, 0);
            return Task.CompletedTask;
        }

    }
}
