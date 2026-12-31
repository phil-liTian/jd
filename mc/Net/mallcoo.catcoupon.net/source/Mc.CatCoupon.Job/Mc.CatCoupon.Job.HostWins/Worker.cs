namespace Mc.CatCoupon.Job.HostWins
{
    public class Worker : BackgroundService
    {
        private readonly ILogger<Worker> _logger;
        private readonly JobApplication jobApplication;
        public Worker(ILogger<Worker> logger, JobApplication _jobApplication)
        {
            _logger = logger;
            this.jobApplication = _jobApplication;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            if (!stoppingToken.IsCancellationRequested)
            {

                await jobApplication.Start();
            }
            else
            {
                jobApplication.Stop();
            }
        }
    }
}