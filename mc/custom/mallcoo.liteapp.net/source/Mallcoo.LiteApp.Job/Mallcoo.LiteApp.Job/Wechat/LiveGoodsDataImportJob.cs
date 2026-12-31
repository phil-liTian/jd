using Mallcoo.LiteApp.Business;
using Mallcoo.LiteApp.Job.Service;
using Quartz;

namespace Mallcoo.LiteApp.Job
{
    public class LiveGoodsDataImportJob : JobBase
    {
        static LiveGoodsDataImportService liveGoodsDataImportService = GlobalAppContext.ServiceProvider.GetRequiredService<LiveGoodsDataImportService>();
        static Log _log = new Log("LiveGoodsDataImportJob");
        static bool _running;

        public override async Task DistributeExecute(IJobExecutionContext context)
        {
            if (_running)
                return;
            _running = true;
            try
            {
                var nextTask = await liveGoodsDataImportService.GetNextTask();
                if (nextTask == null) return;
                try
                {
                    await liveGoodsDataImportService.ImportData(nextTask);
                }
                catch(Exception ex)
                {
                    _log.Info(ex, "LiveGoodsDataImportJob");
                }
             
            }
            catch (Exception ex)
            {
                _log.Info(ex, "LiveGoodsDataImportJob");
            }
            finally
            {
                _running = false;
            }
        }
    }
}
