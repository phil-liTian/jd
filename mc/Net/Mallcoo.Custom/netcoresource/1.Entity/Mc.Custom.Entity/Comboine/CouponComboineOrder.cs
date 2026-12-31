using Mc.Custom.Enum.Coupons.CouponComboine;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.Coupons.Comboine
{
    /// <summary>
    /// 券组合核销记录
    /// </summary>
    [BsonIgnoreExtraElements]
    public class CouponComboineOrder : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场id
        /// </summary>
        public virtual long MallID { get; set; }

        /// <summary>
        /// 商场名称
        /// </summary>
        public virtual string MallName { get; set; }

        /// <summary>
        /// 记录时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 消费订单编号
        /// </summary>
        public string TradeSerialNo { get; set; }
        /// <summary>
        /// 消费订单商户Id
        /// </summary>
        public long ShopId { get; set; }
        /// <summary>
        /// 消费订单金额
        /// </summary>
        public decimal Amount { get; set; }
        /// <summary>
        /// 消费时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime TradeTime { get; set; }
        /// <summary>
        /// 用户Id
        /// </summary>
        public long UID { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 会员卡Id
        /// </summary>
        public string CardNo { get; set; }
        /// <summary>
        /// 核销时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UseTime { get; set; }
        /// <summary>
        /// 券组合规则Id
        /// </summary>
        public long CouponComboineConfigId { get; set; }
        /// <summary>
        /// 核销券数
        /// </summary>
        public int CouponCount { get; set; }
        /// <summary>
        /// 优惠总金额
        /// </summary>
        public decimal PromotionTotal { get; set; }
        /// <summary>
        /// 券核销订单号
        /// </summary>
        public string CouponUseOrderNo { get; set; }
        /// <summary>
        /// 券核销流水号
        /// </summary>
        public string CouponUseTradeSerialNo { get; set; }
        /// <summary>
        /// 券核销返回Code
        /// </summary>
        public int CouponUseCode { get; set; }
        /// <summary>
        /// 券核销返回Message
        /// </summary>
        public string CouponUseMessage { get; set; }
        /// <summary>
        /// 核销的券
        /// </summary>
        public List<CouponComboineOrderCVRItemModel> CouponInfoList { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        public OrderStatus Status { get; set; }

    }
}
