using Mc.ClientUser.Service.MQSubscribe;

namespace Mc.ClientUser.SyncMemberService.Worker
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
            _logger.LogInformation("Worker running at: {time}", DateTimeOffset.Now);
            await Task.CompletedTask;
        }

        public override async Task StartAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("Worker starting at: {time}", DateTimeOffset.Now);
            MQSubscribeHelper.Start();
            _logger.LogInformation("Worker started at: {time}", DateTimeOffset.Now);

            await base.StartAsync(cancellationToken);
        }

    }
}