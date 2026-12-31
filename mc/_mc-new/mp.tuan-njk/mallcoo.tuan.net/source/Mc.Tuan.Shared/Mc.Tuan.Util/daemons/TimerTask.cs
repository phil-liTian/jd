namespace Mc.Tuan.Util
{
    /// <summary>
    /// 定时任务
    /// </summary>
    public class TimerTask
    {
        /// <summary>
        /// 执行key
        /// </summary>
        public string Key { get; set; }

        /// <summary>
        /// 执行任务
        /// </summary>
        public Func<DateTime, Task> Action { get; set; }

        /// <summary>
        /// 执行间隔
        /// </summary>
        public TimeSpan TimeSpan { get; set; }

        /// <summary>
        /// 最后执行时间
        /// </summary>
        public DateTime LastExcuteTime { get; set; }
    }
}
