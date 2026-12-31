using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Common
{
    public class MemberCardGradeChangeRuleModelResponseV3 : ResponseModel<MemberCardGradeChangeRuleModelV3>
    {
    }

    public class MemberCardGradeChangeRuleModelV3
    {
        /// <summary>
        /// 升降级显示类型（0:都不显示；1:显示所有；2:显示升级规则；3:显示降级规则）
        /// </summary>
        public int ShowType { get; set; }
        /// <summary>
        /// 升降规则集合
        /// </summary>
        public List<MCGradeChangeRuleModel> MCGradeChangeRuleList { get; set; }
    }
    /// <summary>
    /// 升降规则集合
    /// </summary>
    public class MCGradeChangeRuleModel
    {
        /// <summary>
        /// 升级规则
        /// </summary>
        public List<string> UpgradeList { get; set; }

        /// <summary>
        /// 降级规则
        /// </summary>
        public List<string> DownGradeList { get; set; }
        /// <summary>
        /// 会员卡名称(目标会员卡)
        /// </summary>
        public string MemberCardName { get; set; }
        /// <summary>
        /// 会员卡卡样图
        /// </summary>
        public string MemberCardPhoto { get; set; }
    }
}
