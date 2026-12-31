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
    /// 标签分类表
    /// </summary>
    [Table("seazen_usertag_type")]
    public class SeazenBIUserTagType : SeazenBIUserTag
    {
        /// <summary>
        /// 标签分类名称
        /// </summary>
        public string name { get; set; }
        /// <summary>
        /// 父级分类ID
        /// </summary>
        public long pid { get; set; }
        /// <summary>
        /// 上级类型名称包含当前分类名称 如 影院业态/会员价值信息
        /// </summary>
        public string parent_path_name { get; set; }
        /// <summary>
        /// 标签级别，0顶级，南京建邺就是0，下边的标签分类为1
        /// </summary>
        public int level { get; set; }
    }
}
