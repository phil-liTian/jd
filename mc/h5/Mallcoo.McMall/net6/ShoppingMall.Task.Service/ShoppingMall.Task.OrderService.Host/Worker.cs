namespace ShoppingMall.Task.OrderService.Host
{
    public class Worker : BackgroundService
    {
        private readonly ILogger<Worker> _logger;

        public Worker(ILogger<Worker> logger)
        {
            _logger = logger;
        }

        protected override async System.Threading.Tasks.Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Worker running at: {time}", DateTimeOffset.Now);
            await System.Threading.Tasks.Task.CompletedTask;
        }

        public override async System.Threading.Tasks.Task StartAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("Worker starting at: {time}", DateTimeOffset.Now);
            HandleHelper.Run();
            _logger.LogInformation("Worker started at: {time}", DateTimeOffset.Now);

            await base.StartAsync(cancellationToken);
        }

        public override async System.Threading.Tasks.Task StopAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("Worker stopping at: {time}", DateTimeOffset.Now);
            HandleHelper.Stop();
            _logger.LogInformation("Worker stopped at: {time}", DateTimeOffset.Now);

            await base.StopAsync(cancellationToken);
        }
    }

}