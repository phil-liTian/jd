using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.Report.Seazen
{
    /// <summary>
    /// 新城用户标签报表
    /// </summary>
    [Table("seazen_usertag_report")]
    public class SeazenBIUserTagReport : SeazenBIUserTag
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long projectid { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>
        public string mobile { get; set; }
        /// <summary>
        /// 会员卡号
        /// </summary>
        public string cardid { get; set; }
        /// <summary>
        /// 标签属性列表
        /// </summary>
        [NotMappedAttribute]
        public List<KeyValuePair<string, string>> Propertys { get; set; } = new List<KeyValuePair<string, string>>();
    }
}
