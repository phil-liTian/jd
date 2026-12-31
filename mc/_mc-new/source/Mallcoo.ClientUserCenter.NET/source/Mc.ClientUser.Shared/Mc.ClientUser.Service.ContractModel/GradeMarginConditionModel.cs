using Mc.ClientUser.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mc.ClientUser.Service.ContractModel
{
    /// <summary>
    /// 
    /// </summary>
    public class GradeMarginConditionModel
    {
        /// <summary>
        /// 目标会员卡名称
        /// </summary>
        public string MemberCardName { get; set; }
        /// <summary>
        /// 目标会员卡ID
        /// </summary>
        public long MemberCardID { get; set; }
        /// <summary>
        /// 当前会员卡ID
        /// </summary>
        public long CurrentMemberCardID { get; set; }
        /// <summary>
        /// 当前会员卡名称
        /// </summary>
        public string CurrentMemberCardName { get; set; }

        /// <summary>
        /// 升级会员卡条件集合(或)
        /// </summary>
        public List<GradeConditionModel> GradeConditionList { get; set; }

        /// <summary>
        /// 升级会员卡条件集合(且)
        /// </summary>
        public List<List<GradeConditionModel>> GradeConditionListAnd { get; set; }
    }

    /// <summary>
    /// 升级会员卡条件
    /// </summary>
    public class GradeConditionModel
    {
        /// <summary>
        /// 升级条件值
        /// </summary>
        public double ConditionValue { get; set; }
        /// <summary>
        /// 当前已获得值
        /// </summary>
        public double CurrentConditionValue { get; set; }
        /// <summary>
        /// 升级条件总值
        /// </summary>
        public double ConditionSumValue { get; set; }
        /// <summary>
        /// 进度值（360）
        /// </summary>
        public double ProgressRate { get; set; }

        /// <summary>
        /// 升级时间条件
        /// </summary>
        public UpGradeTimeCondition UpGradeTimeCondition { get; set; }

        /// <summary>
        /// 升级条件
        /// </summary>
        public UpGradeCondition UpGradeCondition { get; set; }

        public GradeYearCondition GradeYearCondition { get; set; }
    }

    /// <summary>
    /// 
    /// </summary>
    public class GradeMarginConditionModelResponse : ResponseModel<GradeMarginConditionModel>
    {

    }

    public class GradeMarginConditionModelV2Response : ResponseModel<List<GradeMarginConditionModel>>
    {

    }

    public class GradeMarginConditionModelRequest : RequestModel
    {
        public long MallID { get; set; }

        public long UserID { get; set; }
    }
}
