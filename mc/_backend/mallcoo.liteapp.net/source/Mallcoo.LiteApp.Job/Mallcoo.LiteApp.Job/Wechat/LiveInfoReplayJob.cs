using Mallcoo.LiteApp.Business;
using Mallcoo.LiteApp.Job.Service;
using Quartz;

namespace Mallcoo.LiteApp.Job
{
    public class LiveInfoReplayJob : JobBase
    {
        static LiveInfoReplayTaskService liveInfoReplayService = GlobalAppContext.ServiceProvider.GetRequiredService<LiveInfoReplayTaskService>();
        static Log _log = new Log("LiveInfoReplayJob");
        static bool _running;

        public override async Task DistributeExecute(IJobExecutionContext context)
        {
            if (_running)
                return;
            _running = true;
            try
            {
                var nextTask = await liveInfoReplayService.GetNextTask();
                if (nextTask == null) return;
                await liveInfoReplayService.ExecuteTask(nextTask);
            }
            catch (Exception ex)
            {
                _log.Info(ex, "LiveInfoReplayJob");
            }
            finally
            {
                _running = false;
            }
        }
    }
}
