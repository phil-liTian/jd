using Mc.PayCenter.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.PayCenter.MP.Models.ExportTask
{
    public class SearchExportTaskModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 导出任务类型
        /// </summary>
        public ExportTaskType Type { get; set; }

        /// <summary>
        /// 导出任务状态
        /// </summary>
        public ExportTaskStatus Status { get; set; }

        /// <summary>
        /// 导出任务开始时间
        /// </summary>
        public DateTime? StartExportTime { get; set; }

        /// <summary>
        /// 导出任务结束时间
        /// </summary>
        public DateTime? EndExportTime { get; set; }

    }
}