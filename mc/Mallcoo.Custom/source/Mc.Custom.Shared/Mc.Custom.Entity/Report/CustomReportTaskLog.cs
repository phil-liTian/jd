using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.Report
{
    /// <summary>
    /// 定制报表日志
    /// </summary>
    public class CustomReportTaskLog : LIDEntity
    {
        /// <summary>
        /// 业务
        /// </summary>
        public string Business { get; set; }
        /// <summary>
        /// 类型，1=正常
        /// </summary>
        public int Type { get; set; }
        /// <summary>
        /// 信息
        /// </summary>
        public string Message { get; set; }
        /// <summary>
        /// 描述
        /// </summary>
        public string Description { get; set; }
        /// <summary>
        /// 事件时间
        /// </summary>
        public DateTime Time { get; set; }

    }
}
