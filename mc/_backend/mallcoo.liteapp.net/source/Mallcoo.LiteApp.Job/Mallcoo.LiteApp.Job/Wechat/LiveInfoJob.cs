using Mallcoo.LiteApp.Business;
using Mallcoo.LiteApp.Job.Service;
using Quartz;

namespace Mallcoo.LiteApp.Job
{
    public class LiveInfoJob : JobBase
    {
        static LiveInfoService liveInfoService = GlobalAppContext.ServiceProvider.GetRequiredService<LiveInfoService>();
        static Log _log = new Log("LiveInfoJob");
        static bool _running;
        static int pageSize = 10;

        public override async Task DistributeExecute(IJobExecutionContext context)
        {
            if (_running)
                return;
            _running = true;
            try
            {
                var nextData = await liveInfoService.GetNextWxMiniApp();
                var isPauseExecute = nextData.Item1;
                if (isPauseExecute) return;//如果暂停就直接返回
                var wxMiniApp = nextData.Item2;
                if (wxMiniApp == null)//不暂停，但是找不到数据， 说明是执行到最后了
                {
                    //完成一次批次操作
                    await liveInfoService.FinsihOneBatchExecute(recordId: nextData.Item3);
                }
                else
                {
                    //完成一次操作操作
                    await liveInfoService.FinsihOneExecute(recordId: nextData.Item3, wxMiniAppId: wxMiniApp.ID);
                    //执行中间的数据
                    await liveInfoService.GetLiveInfo(wxMiniApp);
                   
                }
            }
            catch (Exception ex)
            {
                _log.Info(ex, "LiveInfoJob");
            }
            finally
            {
                _running = false;
            }
        }
    }
}
