using System;

namespace Mc.CRM3OpenApi.Model.CRM3.DTO
{
    /// <summary>
    /// 只升级会员等级并写入降级白名单
    /// </summary>
    public class UpgradeMemberLevelWithWhiteRequest : BaseRequest
    {
        /// <summary>
        /// 项目Id
        /// </summary>
        public long projectId { get; set; }

        /// <summary>
        /// 用户Id
        /// </summary>
        public long? userId { get; set; }

        /// <summary>
        /// 用户外部编号
        /// </summary>
        public string userRefId { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string mobile { get; set; }

        /// <summary>
        /// 会员卡号
        /// </summary>
        public string cardNo { get; set; }

        /// <summary>
        /// 调整后的目标等级Id
        /// </summary>
        public long positionMemberCardConfigId { get; set; }

        /// <summary>
        /// 白名单有效期开始（与结束同时为空表示永久）
        /// </summary>
        public DateTime? startTime { get; set; }

        /// <summary>
        /// 白名单有效期结束（与开始同时为空表示永久）
        /// </summary>
        public DateTime? endTime { get; set; }

        /// <summary>
        /// 操作人id
        /// </summary>
        public long operateId { get; set; }

        /// <summary>
        /// 操作人姓名
        /// </summary>
        public string @operator { get; set; }

        /// <summary>
        /// 等级调整备注
        /// </summary>
        public string remark { get; set; }
    }
}
