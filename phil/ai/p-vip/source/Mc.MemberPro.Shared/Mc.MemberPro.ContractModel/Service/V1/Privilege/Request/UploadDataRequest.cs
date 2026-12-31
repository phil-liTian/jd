using Mc.MemberPro.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.ContractModel.Service.V1.Privilege
{
    /// <summary>
    /// 上传发放权益记录 入参DTO
    /// </summary>
    public class UploadDataRequest : BaseRequest
    {
        /// <summary>
        /// 请求ID【必填、做幂等验证】
        /// </summary>
        public string RequestID { get; set; }

        /// <summary>
        /// 营销规则ID【与PrivilegeID二选一】
        /// </summary>
        public string RuleID { get; set; }

        /// <summary>
        /// 权益ID【与RuleID二选一】
        /// </summary>
        public long PrivilegeID { get; set; }

        /// <summary>
        /// 商场ID【必填】
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 用户ID【必填】
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 发放渠道【必填】
        /// </summary>
        public PrivilegeGrantChannel GrantChannel { get; set; }

        /// <summary>
        /// 权益类型
        /// </summary>
        public PrivilegeType Type { get; set; }

        /// <summary>
        /// 权益发放类型【必填】
        /// </summary>
        public PrivilegeGrantType GrantType { get; set; }

        /// <summary>
        /// 本次权益发放对应的优惠价值【选填】
        /// </summary>
        public double Cost { get; set; }

        /// <summary>
        /// 权益发放详情描述【选填】
        /// </summary>
        public string GrantContent { get; set; }

        /// <summary>
        /// 权益发放时间【必填】
        /// </summary>
        public DateTime GrantTime { get; set; }

        /// <summary>
        /// 发放的营销资源内容【内部自动化营销必填、第三方选填】
        /// </summary>
        public List<ResourceContent> ResourceContentList { get; set; }
    }
}
