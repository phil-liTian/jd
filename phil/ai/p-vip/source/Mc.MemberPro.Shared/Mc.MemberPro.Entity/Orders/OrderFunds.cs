using Mc.Mall.Enum;
using Mc.MemberPro.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Raven.Data.Entity;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.Entity
{
    /// <summary>
    /// 订单资金流水
    /// </summary>
    [BsonIgnoreExtraElements]
    public class OrderFunds : IEntity<string>
    {
        /// <summary>
        /// ID
        /// </summary>
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        [BsonId]
        public string ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 订单ID（Order.ID）
        /// </summary>
        public long OrderID { get; set; }

        /// <summary>
        /// 订单编号（Order.OrderNo）
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 实际支付金额
        /// </summary>
        public double TotalPrice { get; set; }

        /// <summary>
        /// 实际抵扣积分
        /// </summary>
        public double TotalPoint { get; set; }

        /// <summary>
        /// 支付方式
        /// </summary>
        public PaymentType PaymentType { get; set; }

        /// <summary>
        /// 金额 支付方式（仅支付钱时，此列有值）
        /// </summary>
        public PayType? CashType { get; set; }

        /// <summary>
        /// 操作时间（付款/退款/……）
        /// </summary>
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 流水类别
        /// </summary>
        public TradePipelineType TradePipelineType { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 逻辑删除
        /// </summary>
        public bool Del { get; set; }

        public OrderFunds()
        {
            UpdateTime = DateTime.Now;
        }
    }
}
