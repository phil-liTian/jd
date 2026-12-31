using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.Report
{
    /// <summary>
    /// 定制报表更新任务
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class CustomReportUpdateTask : LIDEntity
    {
        /// <summary>
        /// 报表类型
        /// </summary>
        public string Type { get; set; }
        /// <summary>
        /// 报表参数
        /// </summary>
        public string ReportParam { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 失败
        /// </summary>
        public bool IsFail { get; set; }

    }
}
