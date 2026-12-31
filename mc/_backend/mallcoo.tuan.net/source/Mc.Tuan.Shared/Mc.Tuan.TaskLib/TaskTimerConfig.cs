using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.TaskLib
{
    /// <summary>
    /// 任务定时配置
    /// </summary>
    public class TaskTimerConfig
    {
        /// <summary>
        /// 关键字
        /// </summary>
        public string Key { get; set; }
        /// <summary>
        /// 失败重试间隔，单位秒
        /// </summary>
        public int RetryInterval { get; set; }
        /// <summary>
        /// 首次执行延迟，单位秒
        /// </summary>
        public int Delay { get; set; }
        /// <summary>
        /// 任务过期时间，单位秒
        /// </summary>
        public int Expire { get; set; }
    }
}
