namespace Mc.Tuan.Job.Host
{
    public class Worker : BackgroundService
    {
        private readonly ILogger<Worker> _logger;
        private readonly Boot boot
            ;

        public Worker(ILogger<Worker> logger, Boot _boot)
        {
            _logger = logger;
            this.boot = _boot;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            if (!stoppingToken.IsCancellationRequested)
            {

               await  boot.Start();
            }
            else
            {
                boot.Stop();
            }
        }
    }
}