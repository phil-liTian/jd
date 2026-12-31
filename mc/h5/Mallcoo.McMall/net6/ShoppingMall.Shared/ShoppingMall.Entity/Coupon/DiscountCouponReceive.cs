
using MongoDB.Bson.Serialization.Attributes;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.Coupon
{
    /// <summary>
    /// 电商优惠券投放表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class DiscountCouponReceive : Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        /// 自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        public long MallID { get; set; }
        /// <summary>
        /// 优惠券表ID
        /// </summary>
        public long DiscountCouponID { get; set; }

        /// <summary>
        /// 券中心 券ID
        /// </summary>
        public long CouponID { get; set; }
        /// <summary>
        /// 券中心 投放记录Id
        /// </summary>
        public long BussID { get; set; }
        /// <summary>
        /// 限制列表
        /// </summary>
        public List<ReceiveLimit> ReceiveLimitList { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        public DiscountCouponReceiveStatus ReceiveStatus { get; set; }

        /// <summary>
        /// 投放总量
        /// </summary>
        public long? ReceiveTotal { get; set; }

        /// <summary>
        /// 记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        /// 记录创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 最后修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        /// 最后修改人
        /// </summary>
        public string Updator { get; set; }

        /// <summary>
        /// 最后修改时间
        /// </summary>
        public DateTime UpdateTime { get; set; }
    }

    public class ReceiveLimit
    {
        /// <summary>
        /// 限制类型
        /// </summary>
        public DiscountCouponReceiveLimitType ReceiveLimitType { get; set; }
        /// <summary>
        ///限制数量
        /// </summary>
        public long? Quantity { get; set; }
    }
}
