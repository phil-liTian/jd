using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.TaskLib
{
    /// <summary>
    /// 任务存储配置
    /// </summary>
    public class TaskStorageConfig
    {
        /// <summary>
        /// 任务关键字
        /// </summary>
        public string Key { get; set; }
        /// <summary>
        /// 存储实现类
        /// </summary>
        public string StorageType { get; set; }
        /// <summary>
        /// 与其他任务隔离
        /// </summary>
        public bool Isolated { get; set; }
        /// <summary>
        /// 是否持久化
        /// </summary>
        public bool Durable { get; set; }
    }
}
