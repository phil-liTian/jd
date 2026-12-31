using Mc.Mall.Enum;
using Mc.Tuan.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Dynamic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.Entity
{
    /// <summary>
    /// 团购
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class TuanOffer : Extend, IAutoIncr<long>//, ICloneable
    {
        [BsonId]
        public long ID
        {
            get; set;
        }
        public long MallId { get; set; }
        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 类型
        /// </summary>
        public TuanType Type { get; set; }
        /// <summary>
        /// 分类Id
        /// </summary>
        public long CategoryId { get; set; }
        /// <summary>
        /// 限购
        /// </summary>
        public int BuyLimit { get; set; }
        /// <summary>
        /// 起购数量
        /// </summary>
        public int BuyMinLimit { get; set; }
        /// <summary>
        /// 是否不在列表展示
        /// </summary>
        public bool IsNotShow { get; set; }
        /// <summary>
        /// 市场价
        /// </summary>
        public decimal MarketPrice { get; set; }
        /// <summary>
        /// 买家留言是否必填
        /// </summary>
        public bool BuyerMessageRequired { get; set; }
        /// <summary>
        /// 买家留言显示标题
        /// </summary>
        public string BuyerMessageTitle { get; set; }
        /// <summary>
        /// 买家留言提示文案
        /// </summary>
        public string BuyerMessageTip { get; set; }

        /// <summary>
        /// 团购价
        /// </summary>
        public decimal Price { get; set; }

        /// <summary>
        /// 可退款
        /// </summary>
        public bool CanRefund { get; set; }

        /// <summary>
        /// 券过期自动退款
        /// </summary>
        public bool ExpireAutoRefund { get; set; }

        /// <summary>
        /// 需要退款审核
        /// </summary>
        public bool? NeedRefundAudit { get; set; }

        /// <summary>
        /// 库存
        /// </summary>
        public int Stock { get; set; }
        /// <summary>
        /// 有效开始时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime BeginTime { get; set; }
        /// <summary>
        /// 有效结束时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime EndTime { get; set; }
        /// <summary>
        /// 大图 （关联Mc.Mall.Entity.Photo的ID）
        /// </summary>
        public long BigPhotoID { get; set; }
        /// <summary>
        /// 大图
        /// </summary>
        public string BigImage { get; set; }

        /// <summary>
        /// 小图（关联Mc.Mall.Entity.Photo的ID）
        /// </summary>
        public long SmallPhotoID { get; set; }
        /// <summary>
        /// 小图
        /// </summary>
        public string SmallImage { get; set; }
        /// <summary>
        /// 展示开始时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ShowBeginTime { get; set; }
        /// <summary>
        /// 展示结束时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ShowEndTime { get; set; }
        /// <summary>
        /// 预设购买人数
        /// </summary>
        public int PreSaled { get; set; }
        /// <summary>
        /// 实际购买人数
        /// </summary>
        public int Saled { get; set; }
        /// <summary>
        /// 排序权重
        /// </summary>
        public int Weight { get; set; }
        /// <summary>
        /// 特殊状态
        /// </summary>
        public List<Remark> Remarks { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }
        /// <summary>
        /// 上下架状态[1|上架，0|下架]
        /// </summary>
        public ShelfStatusType ShelfStatus { get; set; }

        ///// <summary>
        ///// 最后修改时间
        ///// </summary>
        //public DateTime ModifyTime { get; set; }
        ///// <summary>
        ///// 最后修改用户
        ///// </summary>
        //public string ModifyUser { get; set; }

        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        ///记录创建人ID
        /// </summary>
        public long CreateID { get; set; }

        /// <summary>
        ///创建人
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        ///最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdateID { get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }
        /// <summary>
        /// 版本号
        /// </summary>
        public int Version { get; set; }
        /// <summary>
        /// 需要会员卡才可购买
        /// </summary>
        public bool NeedMallCard { get; set; }

        /// <summary>
        /// 付费会员专享
        /// </summary>
        public bool PaidMembersOnly { get; set; }

        /// <summary>
        /// 仅支持平安付
        /// </summary>
        public bool AllowPaPayOnly { get; set; }
        /// <summary>
        /// 会员卡类型集合
        /// </summary>
        public List<MallCardTypeObj> MallCardTypes { get; set; }

        /// <summary>
        /// 是否隐藏预设购买人数
        /// </summary>
        public bool IsHidePresetBuy { get; set; }

        /// <summary>
        /// 是否允许人数未满到期成团
        /// </summary>
        public bool IsFormedAtMaturity { get; set; }

        /// <summary>
        /// 成团人数
        /// </summary>
        public int GroupPeopleNumber { get; set; }

        /// <summary>
        /// 拼团有效期,以分钟计数
        /// </summary>
        public long GroupExpire { get; set; }
        /// <summary>
        /// 拼团价
        /// </summary>
        public decimal GroupPrice { get; set; }
        /// <summary>
        /// 拼主价
        /// </summary>
        public decimal GroupMasterPrice { get; set; }

        /// <summary>
        /// 是否支持积分抵扣
        /// </summary>
        public bool IsAllowScoreDeduct { get; set; }

        /// <summary>
        /// 最高抵扣金额
        /// </summary>
        public decimal MaxDeductAmount { get; set; }
        /// <summary>
        /// 最高抵扣积分
        /// </summary>
        public long MaxDeductScore { get; set; }

        /// <summary>
        /// 最小抵现积分
        /// </summary>
        public long MinDeductScore { get; set; }
        /// <summary>
        /// 最小可抵扣金额(以分为单位)
        /// </summary>
        public long MinDeductAmount { get; set; }

        ///// <summary>
        ///// 最多使用积分
        ///// </summary>
        //public long MaxDeductScore { get; set; }

        /// <summary>
        /// 付费会员等级集合
        /// </summary>
        public List<MallCardTypeObj> PaidMemberCardLevels { get; set; }


        /// <summary>
        /// 是否支持动态抵扣积分
        /// </summary>
        public bool? IsAllowDynamicDeduct { get; set; }

        /// <summary>
        /// 团购价需支付金额
        /// </summary>
        public decimal TuanPayAmount { get; set; }
        /// <summary>
        /// 拼团价需支付金额
        /// </summary>
        public decimal GroupPayAmount { get; set; }
        /// <summary>
        /// 拼主价需支付金额
        /// </summary>

        public decimal GroupMasterPayAmount { get; set; }

        /// <summary>
        /// 团购价需支付积分
        /// </summary>
        public long TuanPayScore { get; set; }

        /// <summary>
        /// 拼团价需支付积分
        /// </summary>
        public long GroupPayScore { get; set; }
        /// <summary>
        /// 拼主价需支付积分
        /// </summary>
        public long GroupMasterPayScore { get; set; }

        /// <summary>
        /// 限购参数
        /// </summary>
        public BuyLimitParam BuyLimitParams { get; set; }

        /// <summary>
        /// 是否开启会员优惠
        /// </summary>
        public bool IsOpenMemberLevelDiscount { get; set; }

        /// <summary>
        /// 付费会员优惠
        /// </summary>
        public List<MallCardDiscountObj> PaidMemberCardDiscount { get; set; }

        /// <summary>
        /// 会员优惠
        /// </summary>
        public List<MallCardDiscountObj> MallCardDiscount { get; set; }


        /// <summary>
        /// 是否支持用户转发和分享朋友圈
        /// </summary>
        public bool? AllowShare { get; set; }

		/// <summary>
        /// 是否支持分账
        /// </summary>
        public bool? EnableShareProfit { get; set; }
        /// <summary>
        /// 是否使用适用范围
        /// </summary>
        public bool? IsUseScope { get; set; } = true;
        /// <summary>
        /// 适用范围
        /// </summary>
        public bool? IsOpenScope { get; set; } = true;
        /// <summary>
        /// 券规则集合
        /// </summary>
        public List<long> CouponRuleIdList { get; set; }
        /// <summary>
        /// 券对应商场or商家核销
        /// </summary>

        public List<TuanCoupon> TuanCoupons { get; set; }
        /// <summary>
        /// 范围类型【1、全场通用；2、适合商户】
        /// </summary>
        public int ScopeType { get; set; }
        /// <summary>
        /// 商户集合
        /// </summary>
        public List<long> ShopIDList { get; set; }

        public TuanOffer()
        {
            BeginTime = DateTime.Now;
            EndTime = DateTime.Now.AddMonths(1);
            ShowBeginTime = DateTime.Now;
            ShowEndTime = DateTime.Now.AddMonths(1);
            Status = Status.Normal;
            CreateTime = UpdateTime = DateTime.Now;
            ShelfStatus = ShelfStatusType.ShelfOff;
            BuyMinLimit = 1;
            IsUseScope = true;
            IsOpenScope = true;
        }

        //public object Clone()
        //{
        //    return this.MemberwiseClone();
        //}
    }

    /// <summary>
    /// 团对应券商场Or商户集合
    /// </summary>
    public class TuanCoupon
    {
        /// <summary>
        /// 券规则ID
        /// </summary>
        public long CouponRuleID { get; set; }
        /// <summary>
        /// 是否商场券
        /// </summary>
        public bool IsMallCoupon { get; set; }
        /// <summary>
        /// 券对应商户集合
        /// </summary>
        public List<long> ShopIDList { get; set; }
    }

    /// <summary>
    /// 会员卡类型对象
    /// </summary>
    public class MallCardTypeObj
    {
        public long Id { get; set; }

        public string Name { get; set; }
    }

    [Serializable]
    [BsonIgnoreExtraElements]
    public class Remark
    {
        public string Text { get; set; }

        public int Order { get; set; }

        public string Color { get; set; }
    }

    /// <summary>
    /// 限购参数
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class BuyLimitParam
    {
        /// <summary>
        /// 全局限购
        /// </summary>
        public int GeneralBuyLimit { get; set; }
        /// <summary>
        /// 每日限购
        /// </summary>
        public int DayBuyLimit { get; set; }
        /// <summary>
        /// 每周限购
        /// </summary>
        public int WeekBuyLimit { get; set; }
        /// <summary>
        /// 每月限购
        /// </summary>
        public int MonthBuyLimit { get; set; }
        /// <summary>
        /// 单次限购
        /// </summary>
        public int SingleBuyLimit { get; set; }

        /// <summary>
        /// 检查是否有值
        /// todo:这个方法放到entity里面不是很合适，后续迁移限购逻辑到自己的逻辑中或者营销活动中
        /// </summary>
        /// <returns></returns>
        public bool IsSetLimit()
        {
            int[] buyLimitArray = new int[] {
                this.GeneralBuyLimit,
                this.DayBuyLimit,
                this.WeekBuyLimit,
                this.MonthBuyLimit,
                this.SingleBuyLimit
            };
            return buyLimitArray.Any(limit => limit > 0);
        }

        ///// <summary>
        ///// 周期性限购类型
        ///// </summary>
        //public CyclicLimitType Type { get; set; }
        ///// <summary>
        ///// 限购数量
        ///// </summary>
        //public int LimitQuantity { get; set; }


    }

    /// <summary>
    /// 扩展对象
    /// </summary>
    [Serializable]
    public class Extend
    {
        /// <summary>
        /// 扩展字段
        /// </summary>
        [BsonIgnore]
        //public Dictionary<string, string> Extended { get; set; }
        public dynamic Extended { get; set; }
    }
    /// <summary>
    /// 扩展实体类
    /// </summary>
    public class DynamicDictionary : DynamicObject
    {
        // The inner dictionary.
        Dictionary<string, object> dictionary
            = new Dictionary<string, object>();

        // This property returns the number of elements
        // in the inner dictionary.
        public int Count
        {
            get
            {
                return dictionary.Count;
            }
        }

        // If you try to get a value of a property 
        // not defined in the class, this method is called.
        public override bool TryGetMember(
            GetMemberBinder binder, out object result)
        {
            // Converting the property name to lowercase
            // so that property names become case-insensitive.
            string name = binder.Name.ToLower();

            // If the property name is found in a dictionary,
            // set the result parameter to the property value and return true.
            // Otherwise, return false.
            return dictionary.TryGetValue(name, out result);
        }

        // If you try to set a value of a property that is
        // not defined in the class, this method is called.
        public override bool TrySetMember(
            SetMemberBinder binder, object value)
        {
            // Converting the property name to lowercase
            // so that property names become case-insensitive.
            dictionary[binder.Name.ToLower()] = value;

            // You can always add a value to a dictionary,
            // so this method always returns true.
            return true;
        }

    }


    /// <summary>
    /// 会员卡优惠对象
    /// </summary>
    [Serializable]
    public class MallCardDiscountObj
    {
        /// <summary>
        /// 会员等级Id
        /// </summary>
        public long Id { get; set; }
        /// <summary>
        /// 会员等级名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 市场价
        /// </summary>
        public decimal Price { get; set; }

        /// <summary>
        /// 需支付积分
        /// </summary>
        public long PayScore { get; set; }

        /// <summary>
        /// 需支付金额
        /// </summary>
        public decimal PayAmount { get; set; }
    }
}
