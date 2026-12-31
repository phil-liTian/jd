using Mallcoo.LiteApp.Business;
using Mallcoo.LiteApp.Job.Service;
using Quartz;

namespace Mallcoo.LiteApp.Job
{
    public class LiveGoodsStateUpdateTaskJob : JobBase
    {
        static LiveGoodsService liveGoodsService = GlobalAppContext.ServiceProvider.GetRequiredService<LiveGoodsService>();

        static Log _log = new Log("LiveGoodsStateUpdateTaskJob");
        static bool _running;
        static int pageSize = 10;

        public override async Task DistributeExecute(IJobExecutionContext context)
        {
            if (_running)
                return;
            _running = true;
            try
            {
                var nextTask = await liveGoodsService.GetNextTask();
                if (nextTask == null) return;
                //进行一次更新操作
                try
                {
                    await liveGoodsService.UpdateStatus(nextTask);
                }
                catch(Exception ex)
                {
                    _log.Info(ex, "LiveGoodsStateUpdateTaskJob");
                }
                //删除任务
                await liveGoodsService.DeleteTask(nextTask);
            }
            catch (Exception ex)
            {
                _log.Info(ex, "LiveGoodsStateUpdateTaskJob");
            }
            finally
            {
                _running = false;
            }
        }
    }
}
