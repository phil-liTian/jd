using Mallcoo.LiteApp.Business;
using Mallcoo.LiteApp.Entity;
using Quartz;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mallcoo.LiteApp.Job.Service;

namespace Mallcoo.LiteApp.Job
{
    public abstract class AutoUpgradeJobBase<T>
    {
        static Log _log;
        static bool _running;
        static int _pageSize = 10;

        protected AutoUpgradeJobBase(string logName)
        {
            if(_log == null)
                _log = new Log(logName);
        }

        protected async Task JobExecute(Func<int, int, Task<List<T>>> funcGetPageData,
            Func<T, Task> funcExecuteTask)
        {
            if (_running)
                return;
            _running = true;
            try
            {
                List<T> tasks = null;
                var pageIndex = 1;
                do
                {
                    try
                    {
                        tasks = await funcGetPageData(pageIndex, _pageSize);
                        if (tasks == null || tasks.Count <= 0) continue;
                        foreach (var task in tasks)
                        {
                            await funcExecuteTask(task);
                        }

                        pageIndex++;
                    }
                    catch (Exception ex)
                    {
                        _log.Info(ex, "AutoUpgradeJobBase");
                    }
                } while (tasks != null && tasks.Count == _pageSize);
            }
            catch (Exception ex)
            {
                _log.Info(ex, "AutoUpgradeJobBase");
            }
            finally
            {
                _running = false;
            }
        }
    }
}
