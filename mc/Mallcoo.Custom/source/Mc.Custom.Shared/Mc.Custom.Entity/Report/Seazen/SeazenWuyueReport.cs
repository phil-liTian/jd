using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.Report.Seazen
{
    /// <summary>
    /// 吾悦会员封存表 - 数据由@张伟明侧维护
    /// </summary>
    [Table("wuyue_report")]
    public class SeazenWuyueReport
    {
        /// <summary>
        /// 主键ID
        /// </summary>
        public string id { get; set; }
        /// <summary>
        /// 猫酷项目ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 新城项目ID
        /// </summary>
        [Column("mall_id")]
        public string Mall_Id { get; set; }
    }
}
