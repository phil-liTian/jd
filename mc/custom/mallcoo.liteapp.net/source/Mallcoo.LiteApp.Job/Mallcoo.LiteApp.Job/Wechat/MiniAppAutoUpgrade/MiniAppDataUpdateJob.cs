using Quartz;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mallcoo.LiteApp.Job.Service;
using Mallcoo.LiteApp.Business;
using Mallcoo.LiteApp.Entity;
using System.Threading;

namespace Mallcoo.LiteApp.Job
{
    /// <summary>
    /// 自动升级数据更新任务，自动升级任务第一步
    /// </summary>
    public class MiniAppDataUpdateJob : JobBase
    {
        static WxMiniAppAutoUpgradeService autoUpgradeAppService = new WxMiniAppAutoUpgradeService();
        static Log _log = new Log("MiniAppDataUpdateJob");
        static bool _running;
        static int _pageSize = 10;

        public override async Task DistributeExecute(IJobExecutionContext context)
        {
            if (_running)
                return;
            _running = true;
            try
            {
                List<WxMiniAppAutoUpgradeTask> tasks = null;
                var pageIndex = 1;
                do
                {
                    tasks = await autoUpgradeAppService.GetPageAutoUpgradeBatchTask(pageIndex, _pageSize);
                    if (tasks == null || tasks.Count <= 0) continue;
                    foreach (var task in tasks)
                    {
                        try
                        {
                            await autoUpgradeAppService.AutoUpgradeTask(task);
                        }
                        catch (Exception ex)
                        {
                            _log.Info(ex, "MiniAppDataUpdateJob");
                        }
                    }
                    pageIndex++;
                } while (tasks != null && tasks.Count == _pageSize);
            }
            catch (Exception ex)
            {
                _log.Info(ex, "MiniAppDataUpdateJob");
            }
            finally
            {
                _running = false;
            }
        }
    }
}
