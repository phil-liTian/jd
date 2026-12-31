using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CRM3OpenApi.Model.CRM3.DTO
{
    /// <summary>
    /// 获取升降级规则列表 入参
    /// </summary>
    public class GetGradeChangeRuleRequest : BaseRequest
    {
        public long projectId { get; set; }
        public GetGradeChangeRuleRequest()
        {
        }
    }

    /// <summary>
    /// 获取升降级规则列表 出参 List<GradeChangeRuleDTO>
    /// </summary>
    public class GradeChangeRuleDTO
    {
        /// <summary>
        /// 项目Id
        /// </summary>
        /// <param name=""></param>
        public long projectId { get; set; }

        /// <summary>
        /// 升降级类型
        /// </summary>
        /// <param name=""></param>
        public int gradeType { get; set; }

        /// <summary>
        /// 当前卡类型
        /// </summary>

        public long currentMemberCardConfigId { get; set; }

        /// <summary>
        /// 当前卡类型title
        /// </summary>
        public string currentMemberCardConfigTitle { get; set; }

        /// <summary>
        /// 目标卡类型
        /// </summary>
        public long positionMemberCardConfigId { get; set; }

        /// <summary>
        /// 目标卡类型title
        /// </summary>
        public string positionMemberCardConfigTitle { get; set; }

        /// <summary>
        /// 目标会员卡等级 [0~10 数字越大等级越高]
        /// </summary>
        public int positionCardLevel { get; set; }

        /// <summary>
        /// 升降级规则条件集合
        /// </summary>
        public List<GradeConditionDTO> gradeConditionList { get; set; }

        /// <summary>
        /// 条件类型。1：或，2：且。
        /// </summary>
        public int conditionType { get; set; } = 1;

        public GradeChangeRuleDTO()
        {
            gradeConditionList = new List<GradeConditionDTO>();
        }
    }

    /// <summary>
    /// 升降级规则条件
    /// </summary>
    public class GradeConditionDTO
    {
        /// <summary>
        /// 降级时间条件
        /// </summary>
        public int deGradeTimeCondition { get; set; }

        /// <summary>
        /// 升级时间条件
        /// </summary>
        /// <param name=""></param>
        public int upGradeTimeCondition { get; set; }

        /// <summary>
        /// 降级条件
        /// </summary>
        /// <param name=""></param>
        public int deGradeCondition { get; set; }

        /// <summary>
        /// 升级条件
        /// </summary>
        /// <param name=""></param>
        public int upGradeCondition { get; set; }

        /// <summary>
        /// 升降级数值
        /// </summary>
        /// <param name=""></param>
        public decimal conditionValue { get; set; }

        /// <summary>
        /// 升降级时间年条件（变为当前等级之日起n年内）
        /// </summary>
        /// <param name=""></param>
        public int gradeTimeYearCondition { get; set; }

        /// <summary>
        /// 当前已获得值
        /// </summary>
        /// <param name=""></param>
        public decimal currentConditionValue { get; set; }

        /// <summary>
        /// 升级条件总值
        /// </summary>
        /// <param name=""></param>
        public decimal conditionSumValue { get; set; }

        /// <summary>
        /// 进度值（360）
        /// </summary>
        /// <param name=""></param>
        public double progressRate { get; set; }
        /// <summary>
        /// 自定义-年月日，数值
        /// </summary>
        public int customNumber { get; set; }

        /// <summary>
        /// 自定义-年后指定月日，格式MM/dd如02/05
        /// </summary>
        public string customMonthDay { get; set; }

        /// <summary>
        /// 商户Id集合
        /// </summary>
        public List<long> shopIds { get; set; }
    }
}
