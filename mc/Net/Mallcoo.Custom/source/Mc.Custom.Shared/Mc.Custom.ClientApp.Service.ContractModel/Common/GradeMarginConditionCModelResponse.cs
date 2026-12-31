using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Common
{
    public class GradeMarginConditionCModelResponse : ResponseModel<GradeMarginConditionCModel>
    {
    }

    public class GradeMarginConditionCModel
    {
        /// <summary>
        /// 是否开启会员卡自动升级
        /// </summary>
        public bool IsCardAutoUpgrade { get; set; }

        /// <summary>
        /// 是否开启会员卡自动降级
        /// </summary>
        public bool IsCardAutoDegrade { get; set; }

        /// <summary>
        /// 最近一次等级变更时间
        /// </summary> 
        public DateTime? GradeChangeTime { get; set; }

        /// <summary>
        /// 升级 - 会员卡名称
        /// </summary>
        public string NextMemberCardName { get; set; }

        /// <summary>
        /// 升级 - 升级条件
        /// </summary>
        public List<GradeConditionCModel> GradeConditionList { get; set; }

        /// <summary>
        /// 保级 - 会员卡名称
        /// </summary>
        public string NextGradingMemberCardName { get; set; }

        /// <summary>
        /// 保级 - 保级条件
        /// </summary>
        public List<GradeConditionCModel> GradingGradeConditionList { get; set; }
    }

    public class GradeConditionCModel {
        /// <summary>
        /// 当前值
        /// </summary>
        public string CurrentValue { get; set; }

        /// <summary>
        /// 升级（保级）条件值
        /// </summary>
        public string ConditionValue { get; set; }

        /// <summary>
        /// 升级（保级）条件数字。
        /// </summary>
        public string ConditionNumberValue { get; set; }

        /// <summary>
        /// 进度值（360）
        /// </summary>
        public double ProgressRate { get; set; }

        public string ConditionTitle { get; set; }

    }
}
