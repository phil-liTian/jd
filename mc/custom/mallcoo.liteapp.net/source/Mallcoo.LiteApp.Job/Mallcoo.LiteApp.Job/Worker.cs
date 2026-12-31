namespace Mallcoo.LiteApp.Job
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

                jobApplication.Start();
            }
            else
            {
                jobApplication.Stop();
            }
        }
    }
}