using Mc.Promotion.TaskWorkerService.QuartzJobs;
using Quartz.Logging;

namespace Mc.Promotion.TaskWorkerService
{
    public class Worker : BackgroundService
    {
        private readonly ILogger<Worker> _logger;
        private readonly QuartzService _quartzService;

        public Worker(ILogger<Worker> logger, QuartzService quartzService)
        {
            _logger = logger;
            _quartzService = quartzService;
        }

        protected override Task ExecuteAsync(CancellationToken stoppingToken)
        {
            //LogProvider.SetCurrentLogProvider(new ConsoleLogProvider(_logger));

            /* _quartzService.Connect();
             _quartzService.Start();
             Thread.Sleep(1000);
             _quartzService.AddTrigger("ActivityTaskService-trigger");
             Thread.Sleep(1000);
             _quartzService.AddTrigger("ActivitySendCouponService-trigger");*/

            _logger.LogInformation("进入Worker");

            return Task.CompletedTask;
        }
        /// <summary>
        /// 服务启动
        /// </summary>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public override Task StartAsync(CancellationToken cancellationToken)
        {
            return base.StartAsync(cancellationToken);
        }
        /// <summary>
        /// 服务停止
        /// </summary>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public override Task StopAsync(CancellationToken cancellationToken)
        {
            return base.StopAsync(cancellationToken);
        }

    }
}