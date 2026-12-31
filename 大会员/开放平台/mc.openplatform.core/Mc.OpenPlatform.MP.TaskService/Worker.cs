using ArxOne.MrAdvice.Threading;
using Mc.OpenPlatform.MP.Service.ThirdParty;

namespace Mc.OpenPlatform.MP.TaskService
{
    public class Worker : BackgroundService
    {
        private readonly ILogger<Worker> _logger;
        private ThirdPartyShopCodeService thirdPartyShopCodeService;

        public Worker(ILogger<Worker> logger, ThirdPartyShopCodeService thirdPartyShopCodeService)
        {
            _logger = logger;
            this.thirdPartyShopCodeService = thirdPartyShopCodeService;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Worker running at: {time}", DateTimeOffset.Now);
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await thirdPartyShopCodeService.ExportToOss();
                }
                catch (Exception ex)
                {
                    _logger.LogError("ThirdPartyShopCodeService", ex);
                }
                await Task.Delay(ConfigHelper.GetQueueTime, stoppingToken);
            }
        }
    }
}