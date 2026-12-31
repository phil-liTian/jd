using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity
{
    /// <summary>
    /// 满减 活动
    /// </summary>
    [BsonIgnoreExtraElements]
    public class MoneyOff : Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        /// 编号
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 活动名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 活动有效期【开始时间】
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime BeginTime { get; set; }

        /// <summary>
        /// 活动有效期【结束时间】
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime EndTime { get; set; }

        /// <summary>
        /// 满减类别
        /// </summary>
        public MoneyOffType MoneyOffType { get; set; }

        /// <summary>
        /// 是否上线： true|已上线，false|已下线
        /// </summary>
        public bool IsOnline { get; set; }

        /// <summary>
        /// 优惠集合
        /// </summary>
        public List<MoneyOffDiscount> MoneyOffDiscountList { get; set; }

        /// <summary>
        /// 是否开启预算
        /// </summary>
        public bool OpenBudget { get; set; }

        /// <summary>
        /// 总预算(单位:分)
        /// </summary>
        public long TotalBudget { get; set; }

        /// <summary>
        /// 已分配预算
        /// </summary>
        public long AllotBudget { get; set; }

        /// <summary>
        /// 剩余预算（单位：分），当商户没有分配预算时使用该字段
        /// </summary>
        public long RemainBudget { get; set; }

        /// <summary>
        /// 活动预算说明
        /// </summary>
        public string BudgetDesc { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }

        #region other
        /// <summary>
        /// 记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        /// 最后一次修改时间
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
        #endregion

        /// <summary>
        /// 构造函数
        /// </summary>
        public MoneyOff()
        {
            UpdateTime = CreateTime = DateTime.Now;
            Status = Status.Normal;
        }
    }

    /// <summary>
    /// 优惠
    /// </summary>
    [BsonIgnoreExtraElements]
    public class MoneyOffDiscount
    {
        /// <summary>
        /// 唯一标识
        /// </summary>
        public string UniqueCode{ get; set; }

        /// <summary>
        /// 参与方式 默认按照商户
        /// </summary>
        public MoneyOffJoinMode JoinMode { get; set; }

        /// <summary>
        /// 是否全部商户参与（true：全部商户，false：手动选择商户）
        /// </summary>
        [Obsolete("满减二期更新，对应到 JoinType字段")]
        public bool IsAllShop { get; set; }


        /// <summary>
        /// 是否跨店满减
        /// </summary>
        public bool IsCrossShop { get; set; }

        /// <summary>
        /// 参与类型
        /// </summary>
        public MoneyOffJoinType JoinType { get; set; }

        /// <summary>
        /// 参与商户集合（当选择全部商户参与时（IsAllShop），此列无值）
        /// </summary>
        [Obsolete("满减二期更新，对应到 Items")]
        public List<JoinShop> JoinShopList { get; set; }

        /// <summary>
        /// 选择的商户或者商品集合 如果参与类型为所有商户 则为空
        /// </summary>
        public List<MoneyOffDiscountItem> Items { get; set; }

        /// <summary>
        /// 优惠规则类别。当该字段值为2时，优惠规则列表只有一条数据。
        /// </summary>
        public DiscountRuleType DiscountRuleType { get; set; }

        /// <summary>
        /// 优惠的规则列表
        /// 注：第几条数据就是几级优惠（例：DiscountRuleList[1] = 二级优惠）
        /// </summary>
        public List<DiscountRule> DiscountRuleList { get; set; }
    }


    #region 参与商户
    /// <summary>
    /// 参与商户
    /// </summary>
    [BsonIgnoreExtraElements]
    public class JoinShop
    {
        /// <summary>
        /// 商户ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 商户名称
        /// </summary>
        public string Name { get; set; }
    }
    #endregion

    #region 参与商户或商品
    /// <summary>
    /// 参与的商品或者商户
    /// </summary>
    [BsonIgnoreExtraElements]
    public class MoneyOffDiscountItem
    {

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopId { get; set; }

        /// <summary>
        /// 商户名称
        /// </summary>
        public string ShopName { get; set; }

        /// <summary>
        /// 商品ID 如为按商户则为0
        /// </summary>
        public long ProductId { get; set; }

        /// <summary>
        /// 商品 SkuId 如为按商户则为0
        /// </summary>
        public string PropertyValueIds { get; set; }
    }
    #endregion

    #region 优惠的规则
    /// <summary>
    /// 优惠的规则
    /// </summary>
    [BsonIgnoreExtraElements]
    public class DiscountRule
    {
        /// <summary>
        /// 满N元减：满 XX 元（单位：元，最多两位小数）
        /// 满N件减：满 XX 件（单位：件，一定是正整数）
        /// </summary>
        public decimal SatisfyAmount { get; set; }

        /// <summary>
        /// 优惠类别
        /// </summary>
        public DiscountType DiscountType { get; set; }

        /// <summary>
        /// DiscountType为优惠金额 则为订单优惠金额（单位：元，最多两位小数）
        /// DiscountType为优惠打折 则为订单折扣率（比如 8折 在此处表现就是 0.8）(最多两位小数)
        /// </summary>
        public decimal Discount { get; set; }

        /// <summary>
        /// 单笔订单使用上线 只针对循环满减 为空表示不限 并且必须大于等于折扣金额
        /// </summary>
        public decimal? LimitAmount { get; set; }
    }
    #endregion
}
