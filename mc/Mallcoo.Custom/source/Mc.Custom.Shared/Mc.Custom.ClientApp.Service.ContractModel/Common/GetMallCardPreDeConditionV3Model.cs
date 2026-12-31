using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Common
{
    /// <summary>
    /// 会员预降级
    /// </summary>
    public class GetMallCardPreDeConditionV3Model
    {
        /// <summary>
        /// 用户UID（UserID）
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 会员卡号
        /// </summary>
        public string CardNo { get; set; }

        /// <summary>
        /// 手机号（Mobile）
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 计算开始时间（StartTime）
        /// </summary>
        public DateTime? StartTime { get; set; }

        /// <summary>
        /// 计算结束时间（EndTime）
        /// </summary>
        public DateTime? EndTime { get; set; }

        /// <summary>
        /// 计算执行时间（RunTime）
        /// </summary>
        public DateTime? RunTime { get; set; }

        /// <summary>
        /// 调整前等级（CardTypeBeforeID）
        /// </summary>
        public string CardTypeBeforeID { get; set; }

        /// <summary>
        /// 调整前等级名称（TitleBefore）
        /// </summary>
        public string TitleBefore { get; set; }

        /// <summary>
        /// 需要调整的目标等级（CardTypeAfterID）
        /// </summary>
        public string CardTypeAfterID { get; set; }

        /// <summary>
        /// 需要调整的目标等级名称（TitleAfter）
        /// </summary>
        public string TitleAfter { get; set; }

        /// <summary>
        /// 是否降级（IsDe）
        /// </summary>
        public bool IsDe { get; set; }

        /// <summary>
        /// 降级预计算周期详情
        /// </summary>
        public List<MallCardPreDeDetailModelV3> MallCardPreDeDetailList { get; set; }

        /// <summary>
        /// 降级描述（Remark）
        /// </summary>
        public string Remark { get; set; }

        /// <summary>
        /// 降级规则ID
        /// </summary>
        public string GradeChangeRuleID { get; set; }

        /// <summary>
        /// 规则升降级数值
        /// </summary>
        public double ConditionValue { get; set; }

        /// <summary>
        /// MallCard升降级数值
        /// </summary>
        public double MallCardConditionValue { get; set; }

        /// <summary>
        ///  降级条件:1:积分小于, 2:金额小于, 3:消费次数小于, 4:消费积分小于
        /// </summary>
        public int DeGradeCondition { get; set; }

        /// <summary>
        /// 保级进度
        /// </summary>
        public string GradingPlannedSpeed { get; set; }
    }
    /// <summary>
    /// 降级预计算周期详情
    /// </summary>
    public class MallCardPreDeDetailModelV3
    {
        /// <summary>
        /// 自定义-年月日，数值 ,
        /// </summary>
        public int CustomNumber { get; set; }
        /// <summary>
        /// 降级规则ID
        /// </summary>
        public long GradeChangeRuleID { get; set; }
        /// <summary>
        /// 升降级数值
        /// </summary>
        public double ConditionValue { get; set; }
        /// <summary>
        /// MallCard升降级数值
        /// </summary>
        public double MallCardConditionValue { get; set; }
        /// <summary>
        /// 降级时间条件：1:最近一年, 2:本财年, 3:变为当前等级之日起n年内或者n月内
        /// </summary>
        public int DeGradeTimeCondition { get; set; }
        /// <summary>
        /// 降级条件：1:积分小于, 2:金额小于, 3:消费次数小于, 4:消费积分小于, 
        /// </summary>
        public int DeGradeCondition { get; set; }
        /// <summary>
        ///  升降级时间年条件（变为当前等级之日起n年内）:1代表一年, 2代表二年, 3代表三年, 4代表四年, 5代表五年, 63代表3个月内, 66代表6个月内, 69代表9个月内, 
        ///  1000：自定义年;1001：自定义月;1002：自定义日. = ['1', '2', '3', '4', '5', '63', '66', '69', '1000', '1001', '1002']
        /// </summary>
        public int GradeTimeYearCondition { get; set; }
        /// <summary>
        /// 计算开始时间（StartTime）
        /// </summary>
        public DateTime? StartTime { get; set; }
        /// <summary>
        /// 计算结束时间（EndTime）
        /// </summary>
        public DateTime? EndTime { get; set; }
        /// <summary>
        /// 计算执行时间（RunTime）
        /// </summary>
        public DateTime? RunTime { get; set; }
        /// <summary>
        /// 是否降级（IsDe）：true为降级，false：保级
        /// </summary>
        public bool IsDe { get; set; }
        /// <summary>
        /// 调整前等级（CardTypeBeforeID）
        /// </summary>
        public string CardTypeBeforeID { get; set; }
        /// <summary>
        /// 调整前等级名称（TitleBefore）
        /// </summary>
        public string TitleBefore { get; set; }

        /// <summary>
        /// 需要调整的目标等级（CardTypeAfterID）
        /// </summary>
        public string CardTypeAfterID { get; set; }

        /// <summary>
        /// 需要调整的目标等级名称（TitleAfter）
        /// </summary>
        public string TitleAfter { get; set; }

        /// <summary>
        /// 降级描述（Remark）
        /// </summary>
        public string Remark { get; set; }

        /// <summary>
        /// 保级进度
        /// </summary>
        public string GradingPlannedSpeed { get; set; }
    }
}
