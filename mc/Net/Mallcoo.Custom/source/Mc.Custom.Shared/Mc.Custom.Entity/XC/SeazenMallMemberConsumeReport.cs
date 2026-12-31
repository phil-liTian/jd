using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Custom.Entity.MySQL;

namespace Mc.Custom.Entity.XC
{
    /// <summary>
    /// 新城定制会员封存表-外部触发更新(MySQL)
    /// </summary>
    [Table("seazen_mmc_report")]
    public class SeazenMallMemberConsumeReport : BaseMySQLEntity
    {
        /// <summary>
        /// 报表ID(商场ID-开始时间-结束时间，时间格式为yyyyMMdd)
        /// </summary>
        [Column("report_id")]
        public string ReportID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        [Column("mallid")]
        public long MallID { get; set; }
        /// <summary>
        /// 新城商场ID
        /// </summary>
        [Column("mall_id")]
        public string SeazenMallID { get; set; }
        /// <summary>
        /// 商场名称
        /// </summary>
        [Column("mall_name")]
        public string MallName { get; set; }
        /// <summary>
        /// 开始时间 yyyy-MM-dd
        /// </summary>
        [Column("start_date")]
        public DateTime StartDate { get; set; }
        /// <summary>
        /// 结束时间 yyyy-MM-dd
        /// </summary>
        [Column("end_date")]
        public DateTime EndDate { get; set; }
        /// <summary>
        /// 新增会员
        /// </summary>
        [Column("member")]
        public int Member { get; set; }
        /// <summary>
        /// 会员总数
        /// </summary>
        [Column("member_acc")]
        public int MemberAcc { get; set; }
        /// <summary>
        /// 活跃会员
        /// </summary>
        [Column("active_member")]
        public int ActiveMember { get; set; }
        /// <summary>
        /// 消费金额
        /// </summary>
        [Column("amount_all")]
        public double AmountAll { get; set; }
        /// <summary>
        /// 消费金额(不含超市)
        /// </summary>
        [Column("amount")]
        public double Amount { get; set; }
    }
}
