using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.AllClientService.Entity
{
    /// <summary>
    /// 券规则变更对象
    /// </summary>
    public class RuleChangeNotifyMqModel
    {
        /// <summary>
        /// 集团ID（集团券有值）
        /// </summary>
        public long GroupID { get; set; }

        /// <summary>
        /// 商场ID（商场中的券有值）
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 券模板ID
        /// </summary>
        public long RuleID { get; set; }

        /// <summary>
        /// 券模板编号
        /// </summary>
        public string RuleNo { get; set; }

        /*/// <summary>
        /// 券平台类别
        /// </summary>
        public PlatformType PlatformType { get; set; }*/

        /// <summary>
        /// 所有投放业务PICID集合（如果没有值，则表示该券模板没有在任何一个业务投放过）
        /// </summary>
        public List<long> PICIDList { get; set; }

        /// <summary>
        /// 变更时间
        /// </summary>
        public DateTime ChangeTime { get; set; }
    }
}
