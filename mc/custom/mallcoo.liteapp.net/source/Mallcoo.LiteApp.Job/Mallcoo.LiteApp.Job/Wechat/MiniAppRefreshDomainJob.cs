using Quartz;
using System;
using Mallcoo.LiteApp.Job.Service;
using Mallcoo.LiteApp.Business;

namespace Mallcoo.LiteApp.Job
{
    /// <summary>
    /// 小程序域名数据刷新
    /// </summary>
    public class MiniAppRefreshDomainJob : JobBase
    {
        static MiniAppRefreshDomainService refreshDomainService = new MiniAppRefreshDomainService();
        static Log _log = new Log("MiniAppRefreshDomainJob");
        static bool _running;
        static int pageSize = 10;

        public override async Task DistributeExecute(IJobExecutionContext context)
        {
            if (_running)
                return;
            _running = true;
            try
            {
                var nextData = await refreshDomainService.GetNextWxMiniApp();
                var isPauseExecute = nextData.Item1;
                if (isPauseExecute) return;//如果暂停就直接返回
                var wxMiniApp = nextData.Item2;
                if (wxMiniApp == null)//不暂停，但是找不到数据， 说明是执行到最后了
                {
                    //完成一次批次操作
                    await refreshDomainService.FinsihOneBatchExecute(recordId: nextData.Item3);
                }
                else
                {
                    //执行中间的数据
                    await refreshDomainService.RefreshDomain(wxMiniApp);
                    //完成一次操作操作
                    await refreshDomainService.FinsihOneExecute(recordId: nextData.Item3, wxMiniAppId: wxMiniApp.ID);
                }
            }
            catch (Exception ex)
            {
                _log.Info(ex, "MiniAppRefreshDomainJob");
            }
            finally
            {
                _running = false;
            }
        }
    }
}
