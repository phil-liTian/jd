using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.TaskLib
{
    /// <summary>
    /// 任务信息
    /// </summary>
    public class TaskInfo
    {
        /// <summary>
        /// 关键字
        /// </summary>
        public string Key { get; set; }
        /// <summary>
        /// 标识
        /// </summary>
        public string Id { get; set; }
        /// <summary>
        /// 上下文
        /// </summary>
        public Hashtable Context { get; set; }


        /// <summary>
        /// 延迟时间毫秒数(降低task执行频率)
        /// </summary>
        public int DelayMills { get; set; }

        /// <summary>
        /// 自定义执行时间
        /// </summary>
        public DateTime? CustomRunTime { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public bool IsNeedGuid { get; set; }
        /// <summary>
        /// 是否发布Exchange
        /// </summary>
        public bool IsUseExchange { get; set; }
        /// <summary>
        /// RouteKey
        /// </summary>
        public string RouteKey { get; set; }

    }
}
