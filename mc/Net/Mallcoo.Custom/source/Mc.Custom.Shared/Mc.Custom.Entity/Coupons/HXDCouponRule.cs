using Mc.Custom.Enum.Coupon;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.Coupons
{
    [Serializable]
    [BsonIgnoreExtraElements]
    public class HXDCouponRule : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 核销商户
        /// </summary>
        public List<ApprovalShop> ApprovalShopList { get; set; }


        /// <summary>
        /// 券类型 为空默认 代金券
        /// </summary>
        public HXCCouponType? CouponType { get; set; } = HXCCouponType.Vouchers;


        /// <summary>
        /// 券规则类型；1:单笔 ； 2:单日 ； 3:活动期间
        /// </summary>
        public HXCCouponRuleType RuleType { get; set; }

        /// <summary>
        /// 券规则状态 1:使用中 ；2:已冻结 ； 3:已过期
        /// </summary>
        public HXCCouponRuleStatus? RuleStatus { get; set; }

        /// <summary>
        /// 活动 生效开始时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? ActivityStartTime { get; set; }

        /// <summary>
        /// 活动 生效结束时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? ActivityEndTime { get; set; }

        /// <summary>
        /// 达标金额
        /// </summary>
        public double RuleAmount { get; set; }

        /// <summary>
        /// 折扣金额
        /// </summary>
        public double DiscountAmount { get; set; }

        /// <summary>
        /// 规则生效开始时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? RuleStartTime { get; set; }

        /// <summary>
        /// 规则生效结束时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? RuleEndTime { get; set; }

        /// <summary>
        /// 是否删除
        /// </summary>
        public bool IsDel { get; set; } = false;

        /// <summary>
        /// 创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        public string Creator { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime;

        /// <summary>
        /// 修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        /// 修改人
        /// </summary>
        public string Updator { get; set; }
        /// <summary>
        /// 更新时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? UpdateTime { get; set; }

        public HXDCouponRule()
        {
            ApprovalShopList = new List<ApprovalShop>();
        }


    }


    /// <summary>
    /// 核销商户
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ApprovalShop
    {
        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 商户名称
        /// </summary>
        public string ShopName { get; set; }
    }

}
