using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.Logs
{
    /// <summary>
    /// BI事件数据导入日志
    /// </summary>
    public class BIEventImportLog : LIDEntity
    {
        /// <summary>
        /// 事件唯一标识符
        /// </summary>
        public string unique_id { get; set; }
        /// <summary>
        /// 返回状态码
        /// </summary>
        public int Code { get; set; }
        /// <summary>
        /// 返回状态描述
        /// </summary>
        public string Message { get; set; }
        /// <summary>
        /// 返回TraceID
        /// </summary>
        public string TraceID { get; set; }
        /// <summary>
        /// 记录创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 事件时间
        /// </summary>
        public DateTime Time { get; set; }
        /// <summary>
        /// 事件类型
        /// </summary>
        public string EventType { get; set; }
        /// <summary>
        /// 事件数据
        /// </summary>
        public string EventData { get; set; }
    }
}
