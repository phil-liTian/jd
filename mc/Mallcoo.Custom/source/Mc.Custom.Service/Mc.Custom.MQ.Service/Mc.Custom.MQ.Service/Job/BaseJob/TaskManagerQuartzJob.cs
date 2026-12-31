using Mc.Custom.MQ.Service.Job.Event;
using Quartz;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MQ.Service.Job
{
    public class TaskManagerQuartzJob : IJob
    {
        private static List<IMQSubscribeJob> JobList = new List<IMQSubscribeJob>();
        public static void AddJob(IMQSubscribeJob job)
        {
            JobList.Add(job);
        }
        public static void AddJobAndRun(IMQSubscribeJob job)
        {
            AddJob(job);
            try
            {
                job.Start().Wait();
            }
            catch (Exception ex)
            {
                Mc.Util.LocalLog.GetInstance.LogError($"{job.GetJobName()}-启动错误，{ex.Message}", ex);
            }
        }
        public static void StopAllJob()
        {
            foreach (var job in JobList)
            {
                job.Stop();
            }
        }
        public void Execute(IJobExecutionContext context)
        {
            Action ac = async () =>
            {
                await ExecuteAsync(context);
            };
            ac.Invoke();
        }

        private async Task ExecuteAsync(IJobExecutionContext context)
        {
            //检查配置更新
            foreach (var job in JobList)
            {
                try
                {
                    await job.CheckUpdate();
                }
                catch (Exception ex)
                {
                    Mc.Util.LocalLog.GetInstance.LogError($"{job.GetJobName()}-更新错误，{ex.Message}", ex);
                }
            }
        }


        public static IMQSubscribeJob SearchJob(Func<IMQSubscribeJob, bool> where)
        {
            return JobList.FirstOrDefault(where);
        }

        public static bool delJob(IMQSubscribeJob jobName)
        {
            JobList.Remove(jobName);
            return true;
        }
    }
}
