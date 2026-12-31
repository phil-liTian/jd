using Mc.Custom.Enum.Community;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Community
{
    public class PublishContentModel
    {
        /// <summary>
        /// id
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 内容
        /// </summary>
        public string Content { get; set; }
        /// <summary>
        /// 标题
        /// </summary>
        public string Title { get; set; }
        /// <summary>
        /// 原图
        /// </summary>
        public string OriginalPhoto { get; set; }

        /// <summary>
        /// 审核状态
        /// </summary>
        public AuditStatus AuditStatus { get; set; } = AuditStatus.AuditYes;
        /// <summary>
        ///评论数
        /// </summary>
        public long CommentCount { get; set; }

        /// <summary>
        /// 点赞数
        /// </summary>
        public long LikeCount { get; set; }
        /// <summary>
        /// 审核内容
        /// </summary>
        [JsonIgnore]
        public OperatorLogModel AuditInfo { get; set; }
        /// <summary>
        /// 审核备注
        /// </summary>
        public string AuditRemarks { get { return AuditInfo == null ? "" : AuditInfo.Remarks; } }

    }
    /// <summary>
    /// 审核信息
    /// </summary>
    public class OperatorLogModel
    {
        /**
       * 操作人ID
       */

        public long OperatorID { get; set; }
        /**
         * 操作人名称
         */
        public string OperatorName { get; set; }
        /**
         * 操作时间
         */
        public DateTime OperatorTime { get; set; }
        /**
         * 备注
         */
        public string Remarks { get; set; }
    }
}
