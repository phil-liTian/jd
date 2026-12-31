namespace Mallcoo.Park.ParkingSevice
{
    public class Worker : BackgroundService
    {
        private readonly ILogger<Worker> _logger;
        private ParkingService parkingService;
        public Worker(ILogger<Worker> logger, ParkingService parkingService)
        {
            _logger = logger;
            this.parkingService = parkingService;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Worker running at: {time}", DateTimeOffset.Now);
            try
            {
               await parkingService.OnStart();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "·þÎñÆô¶¯Ê§°Ü");
            }
        }
    }
}