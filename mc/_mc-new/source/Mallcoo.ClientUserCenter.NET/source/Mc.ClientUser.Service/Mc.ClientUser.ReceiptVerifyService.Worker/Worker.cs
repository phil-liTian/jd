using Mc.ClientUser.Service.TaskService.MallCardUpDeTask;
using Mc.ClientUser.Service.TaskService.ReceiptVerifyRecordCancelTask;
using Mc.ClientUser.Service.TaskService.ReceiptVerifyTask;

namespace Mc.ClientUser.ReceiptVerifyService.Worker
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
            ReceiptVerifyServiceHandler.GetInstance.Run();
            RVTaskAddServiceHandler.GetInstance.Run();
            //拍照积分审核单自动取消服务(众包小票审核单)
            ReceiptVerifyRecordCancelServiceHandler.GetInstance.Run();
            _logger.LogInformation("Worker started at: {time}", DateTimeOffset.Now);

            await base.StartAsync(cancellationToken);
        }

        public override async Task StopAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("Worker stopping at: {time}", DateTimeOffset.Now);
            ReceiptVerifyServiceHandler.GetInstance.Stop();
            RVTaskAddServiceHandler.GetInstance.Stop();
            //拍照积分审核单自动取消服务(众包小票审核单)
            ReceiptVerifyRecordCancelServiceHandler.GetInstance.Stop();
            _logger.LogInformation("Worker stopped at: {time}", DateTimeOffset.Now);

            await base.StopAsync(cancellationToken);
        }
    }
}