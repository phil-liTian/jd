using Mc.Coupon.Weixin.Enum.WxCoupon;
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
    /// 发券成功记录
    /// </summary>
    [BsonIgnoreExtraElements]
    public class CouponSuccess : IEntity<string>
    {
        /// <summary>
        /// 发券订单
        /// </summary>
        [BsonId]
        public string ID { get; set; }
        /// <summary>
        /// 发券商场
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 发券商场名
        /// </summary>
        public string MallName { get; set; }
        /// <summary>
        /// 发券用户
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// 用户姓名
        /// </summary>
        public string UserName { get; set; }
        /// <summary>
        /// 用户openid
        /// </summary>
        public string OpenId { get; set; }
        /// <summary>
        /// 券规则id
        /// </summary>
        public string StockID { get; set; }
        /// <summary>
        /// 券id
        /// </summary>
        public string CouponId { get; set; }
        /// <summary>
        /// 发券时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime SendTime { get; set; }
        /// <summary>
        /// 微信券状态
        /// </summary>
        public WxCouponStatus Status { get; set; }
        /// <summary>
        /// 是否核销（通知券中心）
        /// </summary>
        public bool IsConsume { get; set; }
        /// <summary>
        /// 核销时间
        /// </summary>
        public DateTime? ConsumeTime { get; set; }
        /// <summary>
        /// 核销订单号
        /// </summary>
        public string ConsumeTransactionId { get; set; }
        /// <summary>
        /// 是否结算（通知清结算中心）
        /// </summary>
        public bool IsSettlement { get; set; }
        /// <summary>
        /// 结算时间
        /// </summary>
        public DateTime? SettlementTime { get; set; }
    }
}