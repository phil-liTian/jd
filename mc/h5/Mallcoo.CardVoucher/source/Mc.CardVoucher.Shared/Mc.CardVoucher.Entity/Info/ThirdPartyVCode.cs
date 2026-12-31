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
    /// 第三方VCode实体
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ThirdPartyVCode : IEntity<string>
    {
        /// <summary>
        /// 自动增长列
        /// </summary>
        [BsonId]
        public string ID { get; set; }

        /// <summary>
        /// 批次编号
        /// </summary>
        public string BatchNumber { get; set; }

        /// <summary>
        /// 卡券模板ID
        /// </summary>
        [BsonElement(CardVoucherRule.CVRID)]
        public long CardVoucherRuleID { get; set; }

        /// <summary>
        /// 卡券模板编号
        /// </summary>
        public string RuleNo { get; set; }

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
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 验证码
        /// </summary>
        public string VCode { get; set; }

        /// <summary>
        /// 导入时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ImportTime { get; set; }

        /// <summary>
        /// 导入者ID
        /// </summary>
        public long ImportID { get; set; }

        /// <summary>
        /// 导入者姓名
        /// </summary>
        public string ImportName { get; set; }

        /// <summary>
        /// 使用时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UsageTime { get; set; }

        /// <summary>
        /// 使用状态 
        /// </summary>
        public UseCouponState UseState { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public State State { get; set; }

        /// <summary>
        /// 删除者ID
        /// </summary>
        public long DeleteID { get; set; }

        /// <summary>
        /// 删除者姓名
        /// </summary>
        public string DeleteName { get; set; }

        /// <summary>
        /// 删除时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime DeleteTime { get; set; }
    }
}
