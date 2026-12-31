using Mc.Tuan.TaskLib;
using Mc.Tuan.Util;
using Microsoft.Extensions.DependencyInjection;
using Quartz;
using System.Collections.Concurrent;

namespace Mc.Tuan.Job
{
    public abstract class TaskJobBase : DistributeJob
    {
        Log _log = null;
        TaskCenter _taskCenter = null;
        static ConcurrentDictionary<string, TaskRunInfo> _runningDict = new ConcurrentDictionary<string, TaskRunInfo>();
        static bool _running;
        int _maxRunningLimit = 50;//最大并行任务数量
        public TaskJobBase()
        {
            _log = new Log("TaskJobBase");
            _taskCenter = GlobalAppContext.ServiceProvider.GetRequiredService<TaskCenter>();
        }

        protected abstract Task<Tuple<bool, List<TaskRunInfo>>> GetRunInfosAsync(TaskRunInfo lastRunInfo);

        public override async Task DistributeExecute(IJobExecutionContext context)
        {
            await Work(context);
        }
        static TaskRunInfo lastRunInfo = null;

        public async Task Work(IJobExecutionContext context)
        {
            if (_runningDict.Count >= _maxRunningLimit || _running)
                return;
            _running = true;
            Tuple<bool, List<TaskRunInfo>> runInfosResult = null;
            if (_runningDict.Count == 0)
                lastRunInfo = null;
            //do
            //{
            try
            {
                runInfosResult = await GetRunInfosAsync(lastRunInfo);
                List<TaskRunInfo> runInfos = runInfosResult.Item2;
                if (runInfos != null && runInfos.Count > 0)
                {
                    foreach (TaskRunInfo runInfo in runInfos)
                    {
                        lastRunInfo = runInfo;
                        AddRunTask(runInfo);
                    }
                }
            }
            catch (Exception ex)
            {
                _log.Error(ex);
            }
            finally
            {
                _running = false;
            }
            //}
            //while (runInfosResult != null && !runInfosResult.Item1 && !context.Scheduler.IsShutdown && _runningDict.Count < _maxRunningLimit);
        }

        public void AddRunTask(TaskRunInfo runInfo)
        {
            if (_runningDict.TryAdd(runInfo.RunId, runInfo))
            {
                ThreadPool.QueueUserWorkItem((r) => RunTask(r, true), runInfo);
            }
        }

        public void RunTask(object obj, bool remove = false)
        {
            TaskRunInfo runInfo = obj as TaskRunInfo;
            if (runInfo == null)
                return;
            try
            {
                _taskCenter.RunTask(runInfo);
            }
            catch (Exception ex)
            {
                _log.Error(ex);
            }
            finally
            {
                TaskRunInfo arg;
                if (remove)
                    _runningDict.TryRemove(runInfo.RunId, out arg);
            }
        }
    }
}
