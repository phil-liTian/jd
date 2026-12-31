using System;
using Mc.PayCenter.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;

namespace Mc.PayCenter.Entity.Test
{
    [BsonIgnoreExtraElements]
    public class PayOrder:IEntity<String>
    {
        /// <summary>
        /// Key 订单号
        /// </summary>
        [BsonId]
        public string ID { get; set; }

        //
        // 摘要:
        //     支付金额
        public decimal Amount { get; set; }
        //
        // 摘要:
        //     交易创建时间
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
        //
        // 摘要:
        //     过期时间（分钟）
        public int ExpireMintues { get; set; }
        //
        // 摘要:
        //     商场ID
        public long MallId { get; set; }
        //
        // 摘要:
        //     订单描述
        public string OrderDes { get; set; }
        //
        // 摘要:
        //     应用类型（交易中心）
        public int PayTarget { get; set; }
        //
        // 摘要:
        //     集团ID
        public long ProjectId { get; set; }
        //
        // 摘要:
        //     支付成功时跳转的Url
        public string ReturnUrl { get; set; }
        //
        // 摘要:
        //     商户ID
        public long ShopId { get; set; }
        //
        // 摘要:
        //     交易发起人
        public long UserId { get; set; }
        public PayState State { get; set; }
        public int Channel { get; set; }
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime PaymentTime { get; set; }
        /// <summary>
        /// 可退款金额
        /// </summary>
        public decimal RefundableAmount { get; set; }
    }
}
