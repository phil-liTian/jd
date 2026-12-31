using Mc.Settlement.Service.MQSubscribe;
using Mc.Settlement.Service.TaskService;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Mc.Settlement.TaskService.Worker
{
    public class Worker : BackgroundService
    {
        private readonly ILogger<Worker> _logger;
        private readonly IServiceCollection _service;

        public Worker(ILogger<Worker> logger, IServiceCollection service)
        {
            _logger = logger;
            _service = service;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Worker running at: {time}", DateTimeOffset.Now);
            await Task.CompletedTask;
        }

        public override async Task StartAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("Worker starting at: {time}", DateTimeOffset.Now);

            //初始化
            IServiceProvider serviceProvider = _service.BuildServiceProvider();
            //rabbitmq 消费者
            var businessUseSub = serviceProvider.GetService<BusinessUseSub>();
            businessUseSub.Sub();
            //todo 接入tsp
            var onshlper = serviceProvider.GetService<CheckTransactionHandler>();
            onshlper.Run();
            _logger.LogInformation("Worker started at: {time}", DateTimeOffset.Now);

            await base.StartAsync(cancellationToken);
        }

        public override async Task StopAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("Worker stopping at: {time}", DateTimeOffset.Now);
            _logger.LogInformation("Worker stopped at: {time}", DateTimeOffset.Now);

            await base.StopAsync(cancellationToken);
        }
    }
}