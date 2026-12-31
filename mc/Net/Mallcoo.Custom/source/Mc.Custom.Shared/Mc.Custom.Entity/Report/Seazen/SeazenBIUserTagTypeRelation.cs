using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.Report.Seazen
{
    /// <summary>
    /// 标签分类关系表
    /// </summary>
    [Table("seazen_usertag_type_relation")]
    public class SeazenBIUserTagTypeRelation: SeazenBIUserTag
    {
        /// <summary>
        /// 标签分类ID
        /// </summary>
        public long tag_type_id { get; set; }
        /// <summary>
        /// 标签名称ID
        /// </summary>
        public long tag_id { get; set; }
    }
}
