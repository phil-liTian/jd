using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.Report.Seazen
{
    [Table("seazen_usertag_info")]
    public class SeazenBIUserTagInfo : SeazenBIUserTag
    {
        /// <summary>
        /// 英文名称
        /// </summary>
        public string english_name { get; set; }
        /// <summary>
        /// 标签中文名称
        /// </summary>
        public string cn_name { get; set; }
        /// <summary>
        /// 标签值类型 0：枚举(值)，1：数值，2:布尔型
        /// </summary>
        public sbyte tag_value_type { get; set; }
    }
}
