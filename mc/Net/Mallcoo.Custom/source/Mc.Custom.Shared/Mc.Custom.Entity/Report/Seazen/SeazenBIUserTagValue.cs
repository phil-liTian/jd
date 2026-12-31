using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.Report.Seazen
{
    [Table("seazen_usertag_value")]
    public class SeazenBIUserTagValue : SeazenBIUserTag
    {
        /// <summary>
        /// tag主键唯一标识
        /// </summary>
        public long tag_id { get; set; }
        /// <summary>
        /// 标签名code唯一标识
        /// </summary>
        public string tag_value_code { get; set; }
        /// <summary>
        /// 名称
        /// </summary>
        public string tag_value_name { get; set; }
        /// <summary>
        /// 业务含义
        /// </summary>
        public string description { get; set; }
        
    }
}
