using Mc.ClientUser.Service.MQSubscribe.ConsumeBonusCheck;

namespace Mc.ClientUser.TaskService.WebApi
{
    public class Worker : BackgroundService
    {
        private readonly ILogger<Worker> _logger;

        public Worker(ILogger<Worker> logger)
        {
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            await Task.CompletedTask;
        }

        public override async Task StartAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("ConsumeBonusCheck Worker starting: {time}", DateTimeOffset.Now);
            ConsumeBonusCheckSub.Sub();
            await base.StartAsync(cancellationToken);
        }
    }
}
