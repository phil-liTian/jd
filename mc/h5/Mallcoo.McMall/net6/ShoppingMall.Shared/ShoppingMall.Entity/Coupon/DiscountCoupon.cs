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
    /// 电商优惠券
    /// </summary>
    [BsonIgnoreExtraElements]
    public class DiscountCoupon : Repository.IEntity.IAutoIncr<long>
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
        /// 券中心 券ID
        /// </summary>
        public long CouponID { get; set; }

        /// <summary>
        /// 券类别 1 商场券 2 集团券
        /// </summary>
        public CouponCategoryEnum CouponCategory { get; set; }
        /// <summary>
        /// 券中心 券名称
        /// </summary>
        public string CouponName { get; set; }
        /// <summary>
        /// 券中心 券编号
        /// </summary>
        public string CouponCode { get; set; }
        /// <summary>
        /// 券中心 券类型
        /// </summary>
        public CouponType CouponType { get; set; }

        /// <summary>
        /// 限制列表
        /// </summary>
        public List<JoinLimit> JoinLimitList { get; set; }

        /// <summary>
        /// 是否支持叠加 默认false
        /// </summary>
        public bool IsFold { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public DiscountCouponStatus DiscountCouponStatus { get; set; }


        /// <summary>
        /// 是否支持适用商品
        /// </summary>
        public bool SupportProduct { get; set; }

        /// <summary>
        /// 适用商品集合
        /// </summary>
        public List<CouponSkuDto> SkuList { get; set; }

        /// <summary>
        /// 优惠券与满减是否支持叠加 true表示支持
        /// </summary>
        public bool CouponAndMoneyOff { get; set; }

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

    public class JoinLimit
    {
        /// <summary>
        /// 限制类型 
        /// </summary>
        public DiscountCouponJoinLimitType JoinLimitType { get; set; }
        /// <summary>
        /// 限制数量
        /// </summary>
        public long Quantity { get; set; }
    }

    /// <summary>
    /// 优惠券适用商品集合
    /// </summary>
    public class CouponSkuDto
    {

        /// <summary>
        /// 商品Id
        /// </summary>
        public long ProductID { get; set; }

        /// <summary>
        /// 商品属性值ID
        /// </summary>
        public string PropertyValueIds { get; set; }
    }
}
