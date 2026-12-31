using Mc.CardVoucher.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.Entity
{
    /// <summary>
    /// 投放记录
    /// </summary>
    public class OfflineDelivery : IAutoIncr<long>
    {
        /// <summary>
        /// 投放ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 主动发券ID
        /// </summary>
        public long OfflineID { get; set; }

        /// <summary>
        /// 卡券模板ID
        /// </summary>
        [BsonElement(CardVoucherRule.CVRID)]
        public long CardVoucherRuleID { get; set; }

        /// <summary>
        /// 券模板编号
        /// </summary>
        public string CardVoucherRuleNO { get; set; }

        /// <summary>
        /// 券名称
        /// </summary>
        public string CardVoucherRuleName { get; set; }
        
        /// <summary>
        /// 发券方（1:不用核销 2：商场 3：商家）
        /// </summary>
        public VerificationType Verification { get; set; }

        /// <summary>
        /// 参与商家
        /// </summary>
        public JoinShop JoinShop { get; set; }
        
        /// <summary>
        /// 发放商场用户ID集合
        /// </summary>
        public List<JoinMallUser> JoinMallUserIDList { get; set; }

        /// <summary>
        /// 操作类型
        /// </summary>
        public OperatorType OperatorType { get; set; }

        /// <summary>
        /// 操作数量
        /// </summary>
        public int OperatorCount { get; set; }

        /// <summary>
        /// 操作人ID
        /// </summary>
        public long OperatorID { get; set; }

        /// <summary>
        /// 操作人
        /// </summary>
        public string Operator { get; set; }

        /// <summary>
        /// 操作时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime OperatorTime { get; set; }

    }
}
