using Mc.MemberPro.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.ContractModel.MP.OrderRefund
{
    /// <summary>
    /// 权益作废结果Model
    /// </summary>
    public class PrivilegeResultModel
    {
        /// <summary>
        ///自增主键
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 业务类别
        /// </summary>
        public BusinessType BusinessType { get; set; }

        /// <summary>
        /// 业务类别描述
        /// </summary>
        public string BusinessTypeDesc { get; set; }

        /// <summary>
        /// 营销资源类型
        /// </summary>
        public PrivilegeResourceType ResourceType { get; set; }

        /// <summary>
        /// 营销资源类型描述
        /// </summary>
        public string ResourceTypeDesc { get; set; }

        /// <summary>
        /// 第三方ID1（IMS：营销规则ID）
        /// </summary>
        public string ThirdPartyID1 { get; set; }

        /// <summary>
        /// 第三方名称1
        /// </summary>
        public string ThirdPartyName1 { get; set; }

        /// <summary>
        /// 营销资源内容
        /// </summary>
        public string ResourceContent { get; set; }

        /// <summary>
        /// 奖励数量（券：1，积分：积分数）
        /// </summary>
        public double Quantity { get; set; }

        /// <summary>
        /// 退还的奖励数量（券：1，积分：积分数）
        /// </summary>
        public double BackQuantity { get; set; }

        /// <summary>
        /// 作废结果（1：待作废，2：成功，3：失败）
        /// </summary>
        public int InvalidResult { get; set; }

        /// <summary>
        /// 作废结果描述
        /// </summary>
        public string InvalidResultDesc { get; set; }

        /// <summary>
        /// 失败原因
        /// </summary>
        public string InvalidFailDesc { get; set; }
    }
}
