using Mc.Tuan.TaskLib;
using Mc.Tuan.TaskLib.Storage.Mongo;
using Mc.Tuan.Util;
using Microsoft.Extensions.DependencyInjection;
using Quartz;
using System.Collections.Concurrent;

namespace Mc.Tuan.Job
{
    /// <summary>
    /// 订单过期job
    /// </summary>
    [DisallowConcurrentExecution]
    [DependencyIoc(typeof(ExpireOrderTaskJob))]
    public class ExpireOrderTaskJob : DistributeJob
    {
        static MongoTaskJob _executor = null;
        static ExpireOrderTaskJob()
        {
            _executor = new MongoTaskJob();
            _executor._collectionName = TaskConstant.ExpireOrderTaskKey;
        }
        static bool _running;
        public override async Task DistributeExecute(IJobExecutionContext context)
        {
            await _executor.Work(context);
        }
    }
    /// <summary>
    /// 秒杀订单过期job
    /// </summary>
    [DisallowConcurrentExecution]
    public class ExpireFlushOrderTaskJob : DistributeJob
    {
        static MongoTaskJob _executor = null;
        static ExpireFlushOrderTaskJob()
        {
            _executor = new MongoTaskJob();
            _executor._collectionName = TaskConstant.ExpireFlushOrderTaskKey;
        }
        public override async Task DistributeExecute(IJobExecutionContext context)
        {
            await _executor.Work(context);
        }
    }
    /// <summary>
    /// 发券任务
    /// </summary>
    [DisallowConcurrentExecution]
    public class DeliveryCouponTaskJob : DistributeJob
    {
        static Log _log = new Log("DeliveryCouponTaskJob");
        static TaskCenter _taskCenter;
        static ConcurrentDictionary<string, TaskRunInfo> CurrentTasks;
        static TaskRepository taskRep;
        static int limit=50;
        static DateTime _cutTime;
        static bool _running;
        static TaskFactory _factory;

        static DeliveryCouponTaskJob()
        {
            taskRep = GlobalAppContext.ServiceProvider.GetRequiredService<TaskRepository>();
            _taskCenter = GlobalAppContext.ServiceProvider.GetRequiredService<TaskCenter>();
            CurrentTasks = new ConcurrentDictionary<string, TaskRunInfo>();
            _cutTime=new DateTime(2017,1,1);
            var scheduler = new ConcurrentExclusiveSchedulerPair(TaskScheduler.Default, 10).ExclusiveScheduler;
            _factory = new TaskFactory(scheduler);

        }
        
        public override async Task DistributeExecute(IJobExecutionContext context)
        {
            if (CurrentTasks.Count>=limit||_running)
                return;
            if (CurrentTasks.Count == 0)
            {
                _log.Info("delivery coupon task reset query time");
                _cutTime = DateTime.Now.AddDays(-7);
            }
            else
            {
                _log.Info($"delivery coupon task  unreset  time,taskcount:{CurrentTasks.Count},_cutTime:{_cutTime.ToString("yyyy-MM-dd HH:mm:ss")}");
            }
            _running = true;
            try
            {
                var list =
                    await
                        taskRep.GetPreparedEntitysAsync(_cutTime, DateTime.Now, limit,
                            TaskConstant.DeliveryCouponTaskKey);
                if (list.Any())
                {
                    foreach (var task in list)
                    {
                        try
                        {
                            AddTask(task);
                        }
                        catch (Exception ex)
                        {
                            _log.Error(ex);
                        }
                    }
                    //_cutTime = list.Last().RunTime;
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
        }
        void AddTask(TaskRunInfo task)
        {
            if (CurrentTasks.TryAdd(task.RunId, task))
            {
                _log.Info($"insert:{task.RunId}");
                _factory.StartNew(() =>
                {
                    RunTask(task);
                });
                //ThreadPool.QueueUserWorkItem(RunTask, task);
            }
        }
        public void RunTask(TaskRunInfo runInfo)
        {
            //TaskRunInfo runInfo = obj as TaskRunInfo;
            //if (runInfo == null)
            //{
            //    _log.Error($"runninfo null: {JsonConvert.SerializeObject(obj)}");
            //    return;
            //}
            try
            {
                _log.Info($"run:{runInfo.RunId}");
                _taskCenter.RunTask(runInfo);
            }
            catch (Exception ex)
            {
                _log.Error(ex);
            }
            finally
            {
                try
                {
                    TaskRunInfo arg;
                    CurrentTasks.TryRemove(runInfo.RunId, out arg);
                }
                catch (Exception ex)
                {
                    _log.Info($"task remove from dictionary fail,taskid:{runInfo.RunId}");
                    _log.Error(ex);
                }
            }
        }
    }
}
