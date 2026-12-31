using System;
using Mc.Tuan.Enum;

namespace Mc.Tuan.MP.WebSite.Models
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
        public ExportEnum Type { get; set; }

        /// <summary>
        /// 导出任务状态
        /// </summary>
        public TaskState Status { get; set; }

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