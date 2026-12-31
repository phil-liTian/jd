using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.XTD
{
    /// <summary>
    /// 卡等级配置
    /// </summary>
    public class CardRuleConfigModel
    {
        /// <summary>
        /// 卡ID
        /// </summary>
        public long CardID { get; set; }
        /// <summary>
        /// 卡标题
        /// </summary>

        public string CardTitle { get; set; }
        /// <summary>
        /// 卡样
        /// </summary>
        public string CardPhoto { get; set; }
        /// <summary>
        /// 升级规则
        /// </summary>
        public string UpgradeRules { get; set; }
        /// <summary>
        /// 降级规则
        /// </summary>
        public string DegradationRules { get; set; }
        /// <summary>
        /// 排序
        /// </summary>

        public long? Sort { get; set; } = 0;
    }
}
