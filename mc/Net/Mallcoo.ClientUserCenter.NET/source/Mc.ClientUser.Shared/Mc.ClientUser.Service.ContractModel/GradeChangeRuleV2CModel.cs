using Mc.ClientUser.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mc.ClientUser.Service.ContractModel
{
    public class GradeChangeRuleV2CModel
    {
        /// <summary>
        ///商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 升降级类型
        /// </summary>
        public GradeType GradeType { get; set; }
        /// <summary>
        /// 当前卡类型
        /// </summary>
        public long CurrentMemberCardConfigID { get; set; }
        /// <summary>
        /// 当前卡类型title
        /// </summary>
        public string CurrentMemberCardConfigTitle { get; set; }
        /// <summary>
        /// 目标卡类型
        /// </summary>
        public long PositionMemberCardConfigID { get; set; }
        /// <summary>
        /// 目标卡类型title
        /// </summary>
        public string PositionMemberCardConfigTitle { get; set; }

        /// 目标会员卡等级 [0~10 数字越大等级越高]
        /// </summary>
        public CardLevel PositionCardLevel { get; set; }

        /// <summary>
        /// 升降级规则条件集合
        /// </summary>
        public List<GradeCondition> GradeConditionList { get; set; }
    }
    

    /// <summary>
    /// 升降级规则条件
    /// </summary>
    public class GradeCondition
    {
        #region 时间条件
        /// <summary>
        /// 降级时间条件
        /// </summary>
        public DeGradeTimeCondition DeGradeTimeCondition { get; set; }

        /// <summary>
        /// 升级时间条件
        /// </summary>
        public UpGradeTimeCondition UpGradeTimeCondition { get; set; }

        #endregion

        #region 积分条件
        /// <summary>
        /// 降级条件
        /// </summary>
        public DeGradeCondition DeGradeCondition { get; set; }

        /// <summary>
        /// 升级条件
        /// </summary>
        public UpGradeCondition UpGradeCondition { get; set; }

        /// <summary>
        /// 升降级数值
        /// </summary>
        public double ConditionValue { get; set; }
        #endregion

        /// <summary>
        /// 升降级时间年条件（变为当前等级之日起n年内）
        /// </summary>
        public GradeYearCondition GradeTimeYearCondition { get; set; }
    }

    /// <summary>
    /// 升降级参数
    /// </summary>
    public class GradeChangeRuleV2CModelRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }
    }

    public class GradeChangeRuleV2CModelResponse : ResponseModel<List<GradeChangeRuleV2CModel>>
    {

    }
}
