using Mc.CatCoupon.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CatCoupon.Entity
{
    /// <summary>
    /// 猫管家操作记录
    /// </summary>
    [BsonIgnoreExtraElements]
    public class CatOperationRecord : IAutoIncr<long>
    {
        /// <summary>
        /// 主键ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 发券规则表ID(CatSendCoupon)
        /// </summary>
        public long CatSendID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 卡券规则ID
        /// </summary>
        [BsonElement("CVRID")]
        public long CardVoucherRuleID { get; set; }

        /// <summary>
        /// 卡券规则编号
        /// </summary>
        public string CardVoucherRuleNO { get; set; }

        /// <summary>
        /// 卡券规则名称
        /// </summary>
        public string CardVoucherRuleName { get; set; }

        /// <summary>
        /// 发券方（1:不用核销 2：商场 3：商家）
        /// </summary>
        public VerificationType Verification { get; set; }

        /// <summary>
        /// 发券方名称
        /// </summary>
        public string VerificationName { get; set; }

        /// <summary>
        /// 操作类型
        /// </summary>
        public CatOperatorType OperatorType { get; set; }

        /// <summary>
        /// 操作数量
        /// </summary>
        public int OperatorTotal { get; set; }

        /// <summary>
        /// 操作人ID
        /// </summary>
        public long OperatorID { get; set; }

        /// <summary>
        /// 操作人Name
        /// </summary>
        public string OperatorName { get; set; }

        /// <summary>
        /// 操作时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime OperatTime { get; set; }

    }
}
