using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CRM3OpenApi.Model.CRM3.DTO
{
    /// <summary>
    /// 获取会员升降级记录 入参
    /// </summary>
    public class GetGradeRecordsRequest : BaseRequest
    {
        public long projectId { get; set; }
        /// <summary>
        /// 用户外部编号
        /// </summary>
        public string userRefId { get; set; }
        public GetGradeRecordsRequest()
        {
        }
    }

    public class GetGradeRecordRequest : BaseRequest
    {
        public long projectId { get; set; }
        /// <summary>
        /// 用户外部编号
        /// </summary>
        public string userRefId { get; set; }
        public GetGradeRecordRequest()
        {
        }
    }

    /// <summary>
    /// 升降级记录表 出参 List<GradeRecordDTO>
    /// </summary>
    public class GradeRecordDTO
    {
        /// <summary>
        /// 集团ID
        /// </summary>
        public long groupId { get; set; }

        /// <summary>
        /// 会员池Id
        /// </summary>
        /// <param name=""></param>
        public long memberPoolId { get; set; }

        /// <summary>
        /// 升降级规则Id
        /// </summary>
        public long gradeChangeRuleId { get; set; }

        /// <summary>
        /// 升降级类型
        /// </summary>
        public int gradeType { get; set; }

        /// <summary>
        /// 卡号(会员卡卡号)
        /// </summary>
        public string cardNo { get; set; }

        /// <summary>
        /// 用户外部编号
        /// </summary>
        public string userRefId { get; set; }

        /// <summary>
        /// 会员卡Id
        /// </summary>
        public long memberId { get; set; }

        /// <summary>
        /// 消费积分Id
        /// </summary>
        public long consumeBonusId { get; set; }

        /// <summary>
        /// mobile
        /// </summary>
        public string mobile { get; set; }

        /// <summary>
        /// 会员卡等级名称(调整后)
        /// </summary>
        public string titleAfter { get; set; }

        /// <summary>
        /// 会员卡等级ID(调整后)
        /// </summary>
        public long cardTypeAfterId { get; set; }

        /// <summary>
        /// 会员卡等级名称(调整前)
        /// </summary>
        public string titleBefore { get; set; }

        /// <summary>
        /// 会员卡等级ID(调整前)
        /// </summary>
        public long cardTypeBeforeId { get; set; }

        /// <summary>
        /// 是否手动调整
        /// </summary>
        public int isHandAdjustment { get; set; }

        /// <summary>
        /// 升级后积分值
        /// </summary>
        public decimal bonus { get; set; }

        /// <summary>
        /// 升降级时间
        /// </summary>
        public DateTime createTime { get; set; }

        /// <summary>
        /// 计算时间
        /// </summary>
        public DateTime? endTime { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string remark { get; set; }

        /// <summary>
        /// 升降级变更类型
        /// </summary>
        public int? gradeChangeType { get; set; }
    }
}
