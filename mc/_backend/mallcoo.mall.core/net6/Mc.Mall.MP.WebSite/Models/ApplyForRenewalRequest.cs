using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Mall.MP.WebSite.Models
{
    /// <summary>
    /// 续保
    /// </summary>
    public class ApplyForRenewalRequest
    {
        /// <summary>
        /// 维保ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 维保开始日期
        /// </summary>
        public DateTime? StartTime { get; set; }

        /// <summary>
        /// 维保结束日期
        /// </summary>
        public DateTime? EndTime { get; set; }

        /// <summary>
        /// 维保周期|延期天数
        /// </summary>
        public int UnitCount { get; set; }

        /// <summary>
        /// 金额（元）
        /// </summary>
        public decimal Money { get; set; }

        /// <summary>
        /// 编号or理由
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 合同编号
        /// </summary>
        public string ContractNumber { get; set; }

    }
}