using Mc.Tuan.Util;
using Microsoft.Extensions.DependencyInjection;

namespace Mc.Tuan.API.Daemons
{
    /// <summary>
    /// 开始进行相关任务
    /// </summary>
    public class DaemonsInitial
    {
        

        /// <summary>
        /// 开始执行任务
        /// </summary>
        public void Init()
        {
            var daemons = GlobalAppContext.ServiceProvider.GetRequiredService<IDaemons>();
            var tasks = GetTimerTasks();
            foreach (var item in tasks)
            {
                daemons.Set(item);
            }
            daemons.Start();
        }

        /// <summary>
        /// 配置task
        /// </summary>
        /// <returns></returns>
        private List<TimerTask> GetTimerTasks()
        {
            List<TimerTask> tasks = new List<TimerTask>();
            //tasks.Add(new TimerTask()
            //{
            //    Key = "tuanRateLimit",
            //    LastExcuteTime = DateTime.Now.AddDays(-1),
            //    TimeSpan = new TimeSpan(0, 0, 5),
            //    Action = tuanRateLimiterService.CacheStockLimit
            //});

            return tasks;
        }

    }
}
