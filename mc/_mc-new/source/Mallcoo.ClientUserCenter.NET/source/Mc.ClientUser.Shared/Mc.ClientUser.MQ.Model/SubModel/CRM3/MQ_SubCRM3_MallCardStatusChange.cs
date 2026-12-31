using Mc.ClientUser.Enum;
using Mc.Mall.Enum;
using Newtonsoft.Json;
using System;

namespace Mc.ClientUser.MQ.Model.SubModel.CRM3
{
    public class MQ_SubCRM3_MallCardStatusChange
    {
        /// <summary>
        /// 集团ID
        /// </summary>
        public long groupId { get; set; }

        /// <summary>
        ///项目ID
        /// </summary>
        public long projectId { get; set; }

        /// <summary>
        /// 会员ID
        /// </summary>
        public long memberId { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long userId { get; set; }
        /// <summary>
        /// 用户外部编号
        /// </summary>
        public string userRefId { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string mobile { get; set; }

        /// <summary>
        /// bizStatus 0|未设置 1|正常 2|冻结 3|删除
        /// </summary>
        public int bizStatus { get; set; }

        /// <summary>
        /// 标识
        /// </summary>
        public string remark { get; set; }
        /// <summary>
        /// 操作人Id
        /// </summary>
        public long operatorId { get; set; }
        /// <summary>
        /// 操作人
        /// </summary>
        [JsonProperty(PropertyName = "operator")]
        public string Operator { get; set; }
    }
}