using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.TaskLib.Abstract
{
    /// <summary>
    /// 任务存储
    /// </summary>
    public interface ITaskStorage : IDisposable
    {
        /// <summary>
        /// 保存任务信息
        /// </summary>
        /// <param name="info"></param>
        /// <param name="timerConfig"></param>
        /// <param name="storageConfig"></param>
        /// <returns></returns>
        bool SaveTaskInfo(TaskInfo info, TaskTimerConfig timerConfig, TaskStorageConfig storageConfig);
        /// <summary>
        /// 异步保存任务信息
        /// </summary>
        /// <param name="info"></param>
        /// <param name="timerConfig"></param>
        /// <param name="storageConfig"></param>
        /// <returns></returns>
        Task<bool> SaveTaskInfoAsync(TaskInfo info, TaskTimerConfig timerConfig, TaskStorageConfig storageConfig);
        /// <summary>
        /// 释放任务
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        void DisposeTask(TaskRunInfo task, TaskStorageConfig storageConfig);
        /// <summary>
        /// 注册回调
        /// </summary>
        /// <param name="key"></param>
        /// <param name="taskRunner"></param>
        void OnTaskRun(string key, Func<TaskRunInfo, bool> taskRunner);
        /// <summary>
        /// 重试任务
        /// </summary>
        /// <param name="task"></param>
        void RetryTask(TaskRunInfo task, TaskStorageConfig storageConfig);
    }
}
