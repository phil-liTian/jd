using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CRM3OpenApi.Model.CRM3.DTO
{
    /// <summary>
    /// 获取会员预降级记录 入参
    /// </summary>
    public class GetMemberPreDeConditionRequest : BaseRequest
    {
        public long projectId { get; set; }
        /// <summary>
        /// 用户外部编号
        /// </summary>
        public string userRefId { get; set; }
        public GetMemberPreDeConditionRequest()
        {
        }
    }

    /// <summary>
    /// 获取会员预降级记录 出参
    /// </summary>
    public class GetMemberPreDeConditionDTO
    {
        /// <summary>
        /// 用户外部编号
        /// </summary>
        public string userRefId { get; set; }
        /// <summary>
        /// 会员卡号
        /// </summary>
        public string cardNo;

        /// <summary>
        /// 手机号
        /// </summary>
        public string mobile { get; set; }

        /// <summary>
        /// 计算开始时间
        /// </summary>
        public DateTime startTime { get; set; }

        /// <summary>
        /// 计算结束时间
        /// </summary>
        public DateTime endTime { get; set; }

        /// <summary>
        /// 计算执行时间
        /// </summary>
        public DateTime runTime { get; set; }

        /// <summary>
        /// 调整前等级
        /// </summary>
        public long cardTypeBeforeId { get; set; }

        /// <summary>
        /// 调整前等级名称
        /// </summary>
        public string titleBefore { get; set; }

        /// <summary>
        /// 需要调整的目标等级
        /// </summary>
        public long cardTypeAfterId { get; set; }

        /// <summary>
        /// 需要调整的目标等级名称
        /// </summary>
        public string titleAfter { get; set; }

        /// <summary>
        /// 是否降级
        /// </summary>
        public int isDe { get; set; }

        /// <summary>
        /// 降级预计算周期详情
        /// </summary>
        public List<GetMemberPreDeDetailModelDTO> mallCardPreDeDetailList { get; set; }

        /// <summary>
        /// 降级描述
        /// </summary>
        public string remark { get; set; }

        /// <summary>
        /// 降级规则ID
        /// </summary>
        public long gradeChangeRuleId { get; set; }

        /// <summary>
        /// 规则升降级数值
        /// </summary>
        public decimal conditionValue { get; set; }

        /// <summary>
        /// MallCard升降级数值
        /// </summary>
        public decimal mallCardConditionValue { get; set; }

        /// <summary>
        /// 降级条件:1:积分小于, 2:金额小于, 3:消费次数小于, 4:消费积分小于
        /// </summary>
        public int deGradeCondition { get; set; }

        /// <summary>
        /// 保级进度
        /// </summary>
        public string gradingPlannedSpeed { get; set; }


        public GetMemberPreDeConditionDTO()
        {
            mallCardPreDeDetailList = new List<GetMemberPreDeDetailModelDTO>();
        }
    }

    /// <summary>
    /// 降级预计算周期详情
    /// </summary>
    public class GetMemberPreDeDetailModelDTO
    {
        /// <summary>
        /// 降级规则ID
        /// </summary>
        public long gradeChangeRuleID { get; set; }

        /// <summary>
        /// 升降级数值
        /// </summary>
        public decimal conditionValue;

        /// <summary>
        /// member升降级数值
        /// </summary>
        public decimal mallCardConditionValue { get; set; }

        /// <summary>
        /// 降级时间条件：1:最近一年, 2:本财年, 3:变为当前等级之日起n年内或者n月内
        /// </summary>
        public int deGradeTimeCondition { get; set; }

        /// <summary>
        /// 降级条件：1:积分小于, 2:金额小于, 3:消费次数小于, 4:消费积分小于,5:最高单日消费金额小于
        /// </summary>
        public int deGradeCondition { get; set; }

        /// <summary>
        /// 升降级时间年条件（变为当前等级之日起n年内）:1代表一年, 2代表二年, 3代表三年, 4代表四年, 5代表五年, 63代表3个月内, 66代表6个月内, 69代表9个月内, 
        /// </summary>
        public int gradeTimeYearCondition { get; set; }

        /// <summary>
        /// 计算开始时间
        /// </summary>
        public DateTime startTime { get; set; }

        /// <summary>
        /// 计算结束时间
        /// </summary>
        public DateTime endTime { get; set; }

        /// <summary>
        /// 计算执行时间
        /// </summary>
        public DateTime runTime { get; set; }

        /// <summary>
        /// 是否降级
        /// </summary>
        public int isDe { get; set; }

        /// <summary>
        /// 调整前等级
        /// </summary>
        public long cardTypeBeforeID { get; set; }

        /// <summary>
        /// 调整前等级名称
        /// </summary>
        public string titleBefore { get; set; }

        /// <summary>
        /// 需要调整的目标等级
        /// </summary>
        public long cardTypeAfterID { get; set; }

        /// <summary>
        /// 需要调整的目标等级名称
        /// </summary>
        public string titleAfter { get; set; }

        /// <summary>
        /// 降级描述
        /// </summary>
        public string remark { get; set; }

        /// <summary>
        /// 保级进度
        /// </summary>
        public string gradingPlannedSpeed { get; set; }

        /// <summary>
        /// 自定义-年月日，数值
        /// </summary>
        public int customNumber { get; set; }

        /// <summary>
        /// 自定义-年后指定月日，格式MM/dd如02/05
        /// </summary>
        public string customMonthDay { get; set; }

        /// <summary>
        /// 条件类型，1代表“或”，2代表“且”
        /// </summary>
        public int? conditionType { get; set; }

        /// <summary>
        /// 当天消费金额-当天消费金额-当降级条是最高单日消费时有用
        /// </summary>
        public decimal? thatDayConsume { get; set; }
    }
}
