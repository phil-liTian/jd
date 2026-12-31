using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Mall.MP.WebSite.Models
{
    /// <summary>
    /// 审核入参
    /// </summary>
    public class MaintenanceAuditRequest
    {
        /// <summary>
        /// 维保ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 维保历史记录ID
        /// </summary>
        public long HistoryID { get; set; }

        /// <summary>
        /// 审核结果
        /// </summary>
        public bool AuditResult { get; set; }

        /// <summary>
        /// 审核意见
        /// </summary>
        public string Desc { get; set; }
    }
}