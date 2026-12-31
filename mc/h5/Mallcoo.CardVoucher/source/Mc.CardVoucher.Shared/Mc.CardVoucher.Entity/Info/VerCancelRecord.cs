using Mc.CardVoucher.Enum;
using MongoDB.Bson;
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
    /// 撤销核销
    /// </summary>
    [BsonIgnoreExtraElements]
    public class VerCancelRecord : IEntity<string>
    {
        /// <summary>
        /// 自动增长列
        /// </summary>
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 卡券模板ID
        /// </summary>
        [BsonElement(CardVoucherRule.CVRID)]
        public long CardVoucherRuleID { get; set; }

        /// <summary>
        /// 卡券ID
        /// </summary>
        [BsonElement(CardVoucherInfo.CVIID)]
        public long CardVoucherInfoID { get; set; }

        /// <summary>
        /// 卡券类型
        /// </summary>
        public CardVoucherType Type { get; set; }

        /// <summary>
        /// 卡券模板编号
        /// </summary>
        public string RuleNo { get; set; }

        /// <summary>
        /// 卡券名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 验证码
        /// </summary>
        public string VCode { get; set; }

        /// <summary>
        /// 昵称
        /// </summary>
        public string NickName { get; set; }

        /// <summary>
        /// 手机号码
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 撤销原因状态（1：其他;2：由于服务人员失误，多核销了一张；3：核销错了，应该核销其他的券；）
        /// </summary>
        public List<CancelType> CancelTypeList { get; set; }

        /// <summary>
        /// 撤销核销原因描述
        /// </summary>
        public string CancelDesc { get; set; }

        /// <summary>
        /// 核销时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime OperatorTime { get; set; }

        /// <summary>
        /// 撤销核销时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 操作人ID
        /// </summary>
        public long OperatorID { get; set; }

        /// <summary>
        /// 操作方（商场Or商家）
        /// </summary>
        public string Verification { get; set; }

        /// <summary>
        /// 操作人名称
        /// </summary>
        public string OperatorName { get; set; }

    }
}
