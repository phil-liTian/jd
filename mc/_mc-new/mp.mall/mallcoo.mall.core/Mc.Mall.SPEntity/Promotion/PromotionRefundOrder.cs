using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Entity
{
    /// <summary>
    /// 退款单
    /// </summary>
    [BsonIgnoreExtraElements]
    public class PromotionRefundOrder : IAutoIncr<long>
    {
        /// <summary>
        /// 自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 订单ID
        /// </summary>
        public long OrderID { get; set; }

        /// <summary>
        /// 订单号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 退单号
        /// </summary>
        public string RefundOrderNo { get; set; }

        /// <summary>
        /// 是否仅退库存【True:是；False:否】
        /// </summary>
        public bool IsRefundStock { get; set; }

        /// <summary>
        /// 支付中心退单号
        /// </summary>
        public string PayCenterRefundOrderID { get; set; }

        /// <summary>
        /// 活动ID
        /// </summary>
        public long PromotionID { get; set; }

        /// <summary>
        /// 活动名称
        /// </summary>
        public string PromotionName { get; set; }

        /// <summary>
        /// 场次ID
        /// </summary>
        public long SessionID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 用户名
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 用户手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 积分
        /// </summary>
        public double Bonus { get; set; }

        /// <summary>
        /// 金额
        /// </summary>
        public decimal Amount { get; set; }

        /// <summary>
        /// 支付类型
        /// </summary>
        public PromotionPayType PayType { get; set; }

        /// <summary>
        /// 退单状态
        /// </summary>
        public PromotionRefundOrderStatus RefundOrderStatus { get; set; }

        /// <summary>
        /// 退款状态
        /// </summary>
        public PromotionPayState RefundStatus { get; set; }

        /// <summary> 
        /// 积分状态
        /// </summary>
        public PromotionBonusStatus BonusStatus { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 退款时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime RefundTime { get; set; }

        /// <summary>
        /// 自动退款时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? AutoRefundTime { get; set; }

        /// <summary>
        /// 退款原因
        /// </summary>
        public string Reason { get; set; }

        /// <summary>
        /// 是否可以重试
        /// </summary>
        public bool IsRepeat { get; set; } = false;

        #region 修改人
        /// <summary>
        /// 修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }
        /// <summary>
        /// 修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        /// 修改人
        /// </summary>
        public string Updator { get; set; }

        /// <summary>
        /// 描述
        /// </summary>
        public string Desc { get; set; }

        #endregion

        /// <summary>
        /// 退款审核通过时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? RefundAuditPassTime { get; set; }

        /// <summary>
        /// 退款完成时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? RefundComplateTime { get; set; }
        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }
        /// <summary>
        /// 是否商户创建
        /// </summary>
        public bool IsMerchantCreation { get; set; } = false;
        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; } = 0;
        /// <summary>
        /// 商户名称
        /// </summary>
        public string ShopName { get; set; }

        /// <summary>
        /// 退单
        /// </summary>
        public PromotionRefundOrder()
        {
            CreateTime = DateTime.Now;
            RefundTime = DateTime.Now;
            UpdateTime = DateTime.Now;
        }

    }
}
