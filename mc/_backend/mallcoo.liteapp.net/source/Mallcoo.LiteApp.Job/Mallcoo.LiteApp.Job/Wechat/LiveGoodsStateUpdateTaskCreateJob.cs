using Mallcoo.LiteApp.Business;
using Mallcoo.LiteApp.Job.Service;
using Quartz;

namespace Mallcoo.LiteApp.Job
{
    public class LiveGoodsStateUpdateTaskCreateJob : JobBase
    {
        static LiveGoodsStatusUpdateTaskService liveGoodsTaskService = GlobalAppContext.ServiceProvider.GetRequiredService<LiveGoodsStatusUpdateTaskService>();
        static Log _log = new Log("LiveGoodsStateUpdateTaskCreateJob");
        static bool _running;
        static int pageSize = 10;

        public override async Task DistributeExecute(IJobExecutionContext context)
        {
            if (_running)
                return;
            _running = true;
            try
            {
                await liveGoodsTaskService.CreateBatchTask();
            }
            catch (Exception ex)
            {
                _log.Info(ex, "LiveGoodsStateUpdateTaskCreateJob");
            }
            finally
            {
                _running = false;
            }
        }
    }
}
