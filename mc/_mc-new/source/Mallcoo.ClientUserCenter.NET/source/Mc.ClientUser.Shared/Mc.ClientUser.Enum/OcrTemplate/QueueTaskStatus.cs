using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace Mc.ClientUser.Enum.OcrTemplate
{
    /// <summary>
    /// 任务执行状态
    /// </summary>
    public enum QueueTaskStatus
    {
        /// <summary>
        /// 待执行
        /// </summary>
        [Description("待执行")] Awaiting = 0,

        /// <summary>
        /// 已入队（推送TSP）
        /// </summary>
        [Description("已入队（推送TSP）")] Enqueued = 1,

        /// <summary>
        /// 入队错误（推送TSP）
        /// </summary>
        [Description("已入队（推送TSP）")] EnqueueFailed = 2,

        /// <summary>
        /// 处理中
        /// </summary>
        [Description("处理中")] Dequeued = 3,

        /// <summary>
        /// 已失败
        /// </summary>
        [Description("已失败")] DequeueFailed = 4,

        /// <summary>
        /// 已完成
        /// </summary>
        [Description("已完成")] Finished = 5
    }
}
