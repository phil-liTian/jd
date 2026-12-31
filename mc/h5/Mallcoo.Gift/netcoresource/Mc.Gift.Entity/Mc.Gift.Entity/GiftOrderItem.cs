using Mc.Gift.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Gift.Entity
{

    /// <summary>
    /// 订单项
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public  class GiftOrderItem : IAutoIncr<long>
    {
        /// <summary>
        /// ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 订单项
        /// </summary>
        public string  OrderItemNo { get; set; }
        #region  订单
        /// <summary>
        /// 订单id
        /// </summary>
        public long OrderId { get; set; }
        /// <summary>
        /// 交易订单号
        /// </summary>
        public string OrderNo { get; set; }
        #endregion

        #region 退款单
        /// <summary>
        /// 订单id
        /// </summary>
        public long RefundId { get; set; }
        /// <summary>
        /// 退款单号
        /// </summary>
        public string RefundNo { get; set; }
        #endregion
        /// <summary>
        /// 券信息
        /// </summary>
        public List<CouponItem> CouponList { get; set; }

        /// <summary>
        /// 发券统计
        /// </summary>
        public List<CouponSend> CouponSendList { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        public GiftOrderItemStatus Status { get; set; }

        #region 时间
        /// <summary>
        ///创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
        /// <summary>
        ///订单更新时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }
        #endregion
        #region  
        /// <summary>
        /// 订单项总积分
        /// </summary>
        public long Bonus { get; set; }
        /// <summary>
        /// 订单项总金额
        /// </summary>
        public double Amount { get; set; }
        #endregion
        /// <summary>
        /// 是否可退
        /// </summary>
        [BsonIgnore]
        public bool IsRefund { get; set; }
    }
}
