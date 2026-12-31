using Mc.ClientUser.Service.TaskService.CRMSyncTask;
using Mc.ClientUser.Service.TaskService.ThirdPartMemberTask;
using Mc.ClientUser.ThirdPartAgentOnline;

namespace Mc.ClientUser.TaskService.Worker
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
            ThirdPartAgentOnlineContext.InitObserver();
            CRMSyncServiceHandler.GetInstance.Run();
            ThirdPartMemberBindServiceHandler.GetInstance.Run();
            _logger.LogInformation("Worker started at: {time}", DateTimeOffset.Now);

            await base.StartAsync(cancellationToken);
        }

        public override async Task StopAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("Worker stopping at: {time}", DateTimeOffset.Now);
            CRMSyncServiceHandler.GetInstance.Stop();
            ThirdPartMemberBindServiceHandler.GetInstance.Stop();
            _logger.LogInformation("Worker stopped at: {time}", DateTimeOffset.Now);

            await base.StopAsync(cancellationToken);
        }
    }
}