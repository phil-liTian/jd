namespace Mc.Park.OrderExportService
{
    public class Worker : BackgroundService
    {
        private readonly ILogger<Worker> _logger;
        private OrderExportService orderExportService;

        public Worker(ILogger<Worker> logger, OrderExportService orderExportService)
        {
            _logger = logger;
            this.orderExportService = orderExportService;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                _logger.LogInformation("Worker now running at: {time}", DateTimeOffset.Now);
                await orderExportService.HandleExport();
                await Task.Delay(5000, stoppingToken);
            }
        }
    }
}