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
    /// 新城BI用户标签
    /// </summary>
    public class SeazenBIUserTag
    {
        /// <summary>
        /// 自增Id
        /// </summary>
        [Key]
        [Column("id")]
        public long Id { get; set; }
        /// <summary>
        /// 标签值属于哪里，比如南京建邺的，就写 njjx简拼就行，方便区分
        /// </summary>
        public string source { get; set; }

        /// <summary>
        /// 是否删除 0否 1是
        /// </summary>
        [Column("is_delete")]
        public bool IsDelete { get; set; }
    }
}
