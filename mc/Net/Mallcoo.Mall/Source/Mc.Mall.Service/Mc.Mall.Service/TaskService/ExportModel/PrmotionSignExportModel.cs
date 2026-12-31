using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Service.TaskService.ExportModel
{
    // <summary>
    /// 导出报名记录条件Model
    /// </summary>
    public class PrmotionSignExportModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 活动优惠ID
        /// </summary>
        public long PromotionID { get; set; }

        /// <summary>
        /// 报名开始时间
        /// </summary>
        public DateTime? StartTime { get; set; }

        /// <summary>
        /// 报名结束时间
        /// </summary>
        public DateTime? EndTime { get; set; }

        /// <summary>
        /// 场次开始时间
        /// </summary>
        public DateTime? SessionStartTime { get; set; }

        /// <summary>
        /// 报名结束时间
        /// </summary>
        public DateTime? SessionEndTime { get; set; }

        /// <summary>
        /// 报名审核状态
        /// </summary>
        public Enum.AuditStatus? AuditStatus { get; set; }

        /// <summary>
        /// 报名券是否已核销
        /// </summary>
        public bool? IsConsumed { get; set; }

        /// <summary>
        /// 是否需要审核状态
        /// </summary>
        public bool IsAudit { get; set; }

        /// <summary>
        /// 排序字段 (_id[默认])
        /// </summary>
        public string SF { get; set; }

        /// <summary>
        /// 排序方式 desc(倒序)[默认] asc(正序)
        /// </summary>
        public string SD { get; set; }
    }
}
