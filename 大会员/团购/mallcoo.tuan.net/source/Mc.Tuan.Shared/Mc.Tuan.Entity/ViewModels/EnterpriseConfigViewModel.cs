using System.ComponentModel.DataAnnotations.Schema;

namespace Mc.Tuan.Entity
{

    [NotMapped]
    public class EnterpriseConfigViewModel : EnterpriseConfig
    {
        /// <summary>
        /// 状态描述
        /// </summary>
        public string StatusDesc { get; set; }

        /// <summary>
        /// 展示开始时间
        /// </summary>
        public string ShowBeginTimeDesc { get; set; }
        /// <summary>
        /// 展示结束时间
        /// </summary>
        public string ShowEndTimeDesc { get; set; }
    }
}
