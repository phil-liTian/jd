using Mc.Custom.Entity.MySQL;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.XYTGH
{
    /// <summary>
    /// 兴业太古汇菁英会会员
    /// </summary>
    [Table("xytgh_report_park_taguser")]
    public class XYTGHMemberElite : MySQL.BaseMySQLEntity
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        [Column("uid")]
        public long UID { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>
        [Column("mobile")]
        public string Mobile { get; set; }
        ///// <summary>
        ///// 姓名
        ///// </summary>
        //[Column("")]
        //public string Name { get; set; }
        /// <summary>
        /// 会员卡号
        /// </summary>
        [Column("card_no")]
        public string CardNo { get; set; }
        /// <summary>
        /// 会员卡级名称
        /// </summary>
        [Column("card_type")]
        public string CardTitle { get; set; }
        /// <summary>
        /// 是否匹配标签
        /// </summary>
        [Column("status")]
        public byte Status { get; set; }

        /// <summary>
        /// 会员卡时间
        /// </summary>
        [NotMapped]
        public DateTime CardTime { get; set; }
    }
}
