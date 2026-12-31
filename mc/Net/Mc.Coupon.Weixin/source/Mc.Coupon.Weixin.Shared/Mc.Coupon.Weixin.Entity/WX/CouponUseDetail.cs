using Mc.Coupon.Weixin.Enum.WxCoupon;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace Mc.Coupon.Weixin.Entity.WX
{
    /// <summary>
    /// 券核销明细
    /// </summary>
    [BsonIgnoreExtraElements]
    public class CouponUseDetail : IEntity<string>
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 自定义生成的唯一单号
        /// </summary>
        public string RefID { get; set; }
        /// <summary>
        /// 商场
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 券批次ID
        /// </summary>
        public string StockId { get; set; }
        /// <summary>
        /// 券ID
        /// </summary>
        public string CouponId { get; set; }
        /// <summary>
        /// 优惠类型（文字描述）
        /// </summary>
        public string CouponDesc { get; set; }
        /// <summary>
        /// 优惠金额
        /// </summary>
        public long CouponAmount { get; set; }
        /// <summary>
        /// 订单总金额
        /// </summary>
        public long OrderAmount { get; set; }
        /// <summary>
        /// 券相关订单交易类型
        /// </summary>
        public CouponTransactionType TransactionType { get; set; }
        /// <summary>
        /// 交易订单号
        /// </summary>
        public string TransactionId { get; set; }
        /// <summary>
        /// 交易时间
        /// </summary>
        public DateTime TransactionTime { get; set; }
        /// <summary>
        /// 消耗商户号
        /// </summary>
        public string ConsumeMchId { get; set; }
        /// <summary>
        /// 设备号
        /// </summary>
        public string EquipmentId { get; set; }
        /// <summary>
        /// 银行流水号
        /// </summary>
        public string BankTransactionId { get; set; }
        /// <summary>
        /// 商品信息
        /// </summary>
        public string GoodsDetail { get; set; }
        /// <summary>
        /// 创建时间（下载文件处理的时间）
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 结算状态
        /// </summary>
        public ExecuteStatus SettlementExecuteStatus { get; set; }
        public CouponUseDetail()
        {
            CreateTime = DateTime.Now;
        }
    }
}