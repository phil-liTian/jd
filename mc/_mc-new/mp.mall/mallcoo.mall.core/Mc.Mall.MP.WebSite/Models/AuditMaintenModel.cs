using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Mall.MP.WebSite.Models
{
    /// <summary>
    /// 审核前展示的信息
    /// </summary>
    public class AuditMaintenModel
    {
        /// <summary>
        /// 维保ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 开始时间
        /// </summary>
        public string StarTime { get; set; }

        /// <summary>
        /// 结束时间
        /// </summary>
        public string EndTime { get; set; }

        /// <summary>
        /// 年限Or时限
        /// </summary>
        public string UnitCountStr { get; set; }

        /// <summary>
        /// 缴纳费用
        /// </summary>
        public string Money { get; set; }

        /// <summary>
        /// 合同编号Or延期理由
        /// </summary>
        public string Desc { get; set; }

    }
}