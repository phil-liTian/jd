using Mc.ClientUser.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mc.ClientUser.Service.ContractModel
{
    public class GetMallCardPreDeConditionResponse : ResponseModel<MallCardPreDeConditionModel>
    {

    }

    public class GetMallCardPreDeConditionRequest : RequestModel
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
    /// <summary>
    /// 降级预计算Model
    /// </summary>
    public class MallCardPreDeConditionModel
    {
        /// <summary>
        ///     用户UID（UserID）
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        ///     会员卡号
        /// </summary>
        public string CardNo { get; set; }

        /// <summary>
        ///     手机号（Mobile）
        /// </summary>
        public string Mobile
        {
            get
            {
                if (!string.IsNullOrWhiteSpace(_Mobile) && _Mobile.StartsWith("Phone"))
                {
                    return "";
                }

                return _Mobile;
            }

            set { _Mobile = value; }
        }
        /// <summary>
        ///手机号
        /// </summary>
        private string _Mobile { get; set; }

        /// <summary>
        ///     计算开始时间（StartTime）
        /// </summary>
        public DateTime StartTime { get; set; }

        /// <summary>
        ///     计算结束时间（EndTime）
        /// </summary>
        public DateTime EndTime { get; set; }

        /// <summary>
        ///     计算执行时间（RunTime）
        /// </summary>
        public DateTime RunTime { get; set; }

        /// <summary>
        ///     调整前等级（CardTypeBeforeID）
        /// </summary>
        public long CardTypeBeforeID { get; set; }

        /// <summary>
        ///     调整前等级名称（TitleBefore）
        /// </summary>
        public string TitleBefore { get; set; }

        /// <summary>
        ///     需要调整的目标等级（CardTypeAfterID）
        /// </summary>
        public long CardTypeAfterID { get; set; }

        /// <summary>
        ///     需要调整的目标等级名称（TitleAfter）
        /// </summary>
        public string TitleAfter { get; set; }

        /// <summary>
        ///     是否降级（IsDe）
        /// </summary>
        public bool IsDe { get; set; }

        /// <summary>
        ///     降级预计算周期详情
        /// </summary>
        public List<MallCardPreDeDetailModel> MallCardPreDeDetailList { get; set; }

        /// <summary>
        ///     降级描述（Remark）
        /// </summary>
        public string Remark { get; set; }

        /// <summary>
        ///     降级规则ID
        /// </summary>
        public long GradeChangeRuleID { get; set; }

        /// <summary>
        /// 规则升降级数值
        /// </summary>
        public double ConditionValue { get; set; }

        /// <summary>
        ///     MallCard升降级数值
        /// </summary>
        public double MallCardConditionValue { get; set; }

        /// <summary>
        ///     降级条件:1:积分小于, 2:金额小于, 3:消费次数小于, 4:消费积分小于
        /// </summary>
        public DeGradeCondition DeGradeCondition { get; set; }

        /// <summary>
        /// 保级进度
        /// </summary>
        public string GradingPlannedSpeed { get; set; }

    }

    /// <summary>
    /// 降级预计算周期详情
    /// </summary>
    public class MallCardPreDeDetailModel
    {
        /// <summary>
        ///     降级规则ID
        /// </summary>
        public long GradeChangeRuleID { get; set; }

        /// <summary>
        ///     升降级数值
        /// </summary>
        public double ConditionValue { get; set; }

        /// <summary>
        ///     MallCard升降级数值
        /// </summary>
        public double MallCardConditionValue { get; set; }

        /// <summary>
        ///     降级时间条件：1:最近一年, 2:本财年, 3:变为当前等级之日起n年内或者n月内
        /// </summary>
        public DeGradeTimeCondition DeGradeTimeCondition { get; set; }

        /// <summary>
        ///     降级条件：1:积分小于, 2:金额小于, 3:消费次数小于, 4:消费积分小于, 5:最高单日消费金额小于
        /// </summary>
        public DeGradeCondition DeGradeCondition { get; set; }

        /// <summary>
        ///     升降级时间年条件（变为当前等级之日起n年内）:1代表一年, 2代表二年, 3代表三年, 4代表四年, 5代表五年, 63代表3个月内, 66代表6个月内, 69代表9个月内, 
        /// </summary>
        public GradeYearCondition GradeTimeYearCondition { get; set; }

        /// <summary>
        ///     计算开始时间（StartTime）
        /// </summary>
        public DateTime StartTime { get; set; }

        /// <summary>
        ///     计算结束时间（EndTime）
        /// </summary>
        public DateTime EndTime { get; set; }

        /// <summary>
        ///     计算执行时间（RunTime）
        /// </summary>
        public DateTime RunTime { get; set; }

        /// <summary>
        ///     是否降级（IsDe）：true为降级，false：保级
        /// </summary>
        public bool IsDe { get; set; }

        /// <summary>
        ///     调整前等级（CardTypeBeforeID）
        /// </summary>
        public long CardTypeBeforeID { get; set; }


        /// <summary>
        ///     调整前等级名称（TitleBefore）
        /// </summary>
        public string TitleBefore { get; set; }

        /// <summary>
        ///     需要调整的目标等级（CardTypeAfterID）
        /// </summary>
        public long CardTypeAfterID { get; set; }

        /// <summary>
        ///     需要调整的目标等级名称（TitleAfter）
        /// </summary>
        public string TitleAfter { get; set; }

        /// <summary>
        ///     降级描述（Remark）
        /// </summary>
        public string Remark { get; set; }

        /// <summary>
        /// 保级进度
        /// </summary>
        public string GradingPlannedSpeed { get; set; }
        /// <summary>
        /// 自定义-年月日，数值
        /// </summary>
        public int CustomNumber { get; set; }

        /// <summary>
        /// 自定义-年后指定月日，格式MM/dd如02/05
        /// </summary>
        public string CustomMonthDay { get; set; }

        /// <summary>
        /// 条件类型，1代表“或”，2代表“且”
        /// </summary>
        public int? ConditionType { get; set; }

        /// <summary>
        /// 当天消费金额-当降级条是最高单日消费时有用（DeGradeCondition=5）
        /// </summary>
        public decimal? ThatDayConsume { get; set; }
    }
}
