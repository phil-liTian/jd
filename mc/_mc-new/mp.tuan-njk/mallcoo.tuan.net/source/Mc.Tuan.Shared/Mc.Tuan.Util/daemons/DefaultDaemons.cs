using Mc.Tuan.Util.Cache;
using Microsoft.Extensions.DependencyInjection;

namespace Mc.Tuan.Util
{
    /// <summary>
    /// 默认守护
    /// ioc单例
    /// </summary>
    public class DefaultDaemons : IDaemons
    {
        private List<TimerTask> timerTasks = new List<TimerTask>();
        private IDistributedCache distributedCache = GlobalAppContext.ServiceProvider.GetRequiredService<IDistributedCache>();
        private DateTime lastExcuteTime = DateTime.Now.AddDays(-1);
        Log _log = new Log("DefaultDaemons");

        /// <summary>
        /// 设置执行任务
        /// </summary>
        /// <param name="key"></param>
        /// <param name="action"></param>
        /// <param name="timeSpan"></param>
        public void Set(TimerTask timerTask)
        {
            timerTasks.Add(timerTask);
        }

        /// <summary>
        /// 分布式执行命令
        /// </summary>
        /// <param name="timespan"></param>
        /// <returns></returns>
        private bool DispatcherExcute(TimeSpan timespan)
        {
            try
            {
                var key = "TuanCacheUpdateTimmer";
                var getResult = distributedCache.SetNx(key, "123", timespan);
                return getResult;
            }
            catch (Exception)
            {
            }
            return true;//如果一直失败，数据同步更新;
        }


        /// <summary>
        /// 开始守护
        /// </summary>
        public void Start()
        {
            // 这个try catch保证action执行异常的时候，timer不会出现问题
            //System.Timers.Timer timer = new System.Timers.Timer(5000);
            //timer.AutoReset = true;
            //timer.Enabled = true;
            //timer.Elapsed += new System.Timers.ElapsedEventHandler((sender, e) =>
            //{
            //    try
            //    {

            //        foreach (var item in timerTasks)
            //        {
            //            //超过执行时间
            //            if (DateTime.Now - item.LastExcuteTime > item.TimeSpan)
            //            {
            //                if (DispatcherExcute(item.TimeSpan))
            //                {

            //                    item.Action(lastExcuteTime).Wait();
            //                    item.LastExcuteTime = DateTime.Now;
            //                }
            //            }
            //        }
            //        lastExcuteTime = DateTime.Now;
            //    }
            //    catch (Exception ex)
            //    {
            //        _log.Error(ex);
            //    }
            //});
        }

    }
}
