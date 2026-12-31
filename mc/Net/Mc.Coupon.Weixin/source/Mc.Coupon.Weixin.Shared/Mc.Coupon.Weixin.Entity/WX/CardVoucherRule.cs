using Mc.Coupon.Weixin.Enum;
using Mc.Coupon.Weixin.Enum.ConponCenter;
using Mc.Coupon.Weixin.Enum.WxCoupon;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;

namespace Mc.Coupon.Weixin.Entity.WX
{
    /// <summary>
    /// 卡券规则信息实体
    /// </summary>
    [BsonIgnoreExtraElements]
    public class CardVoucherRule : IAutoIncr<long>
    {
        /// <summary>
        /// 卡券规则ID【必填】
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 券模板编号（自定义生成）
        /// </summary>
        public string RuleID { get; set; }
        /// <summary>
        /// 卡券规则（微信券批次）编号【必填】
        /// </summary>
        public string RuleNo { get; set; }

        /// <summary>
        /// 卡券规则名称
        /// </summary>
        public string RuleName { get; set; }

        /// <summary>
        /// 商场ID【必填】
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }
        /// <summary>
        /// 商场Logo
        /// </summary>
        public string MallLogo{ get; set; }
        /// <summary>
        /// 总库存【必填】
        /// </summary>
        public long StoreCount { get; set; }
        /// <summary>
        /// 剩余库存【必填】
        /// </summary>
        public long StoreOverCount { get; set; }

        /// <summary>
        /// 参与商家集合（核销商户）【有则必填】
        /// </summary>
        public List<JoinShop> JoinShopList { get; set; }

        /// <summary>
        /// 状态【必填】
        /// </summary>
        public State State { get; set; }
        /// <summary>
        /// 卡券类型【选填】
        /// </summary>
        public CardVoucherType Type { get; set; }
        /// <summary>
        /// 微信券规则状态
        /// </summary>
        public WxStockStatus StockStatus { get; set; }
        /// <summary>
        /// 单张券面额，单位分
        /// </summary>
        public long CouponAmount { get; set; }
        /// <summary>
        /// 券规则总金额，单位分
        /// </summary>
        public long MaxAmount { get; set; }
        /// <summary>
        /// 批次创建时间
        /// </summary>
        public DateTime StockCreateTime { get; set; }
        /// <summary>
        /// 微信券json字符串
        /// </summary>
        public string StockEntity { get; set; }
        /// <summary>
        /// 批次描述信息
        /// </summary>
        public string Description { get; set; }
        /// <summary>
        /// 单天最高发券数
        /// </summary>
        public int MaxCouponByDay { get; set; }
        /// <summary>
        /// 单天最高消耗金额，单位分
        /// </summary>
        public long MaxAmountByDay { get; set; }
        /// <summary>
        /// 使用券金额门槛，单位分
        /// </summary>
        public long TransactionMinNum { get; set; }
        /// <summary>
        /// 已发券数量
        /// </summary>
        public long DistributedCoupons { get; set; }
        /// <summary>
        /// 单用户领券限制
        /// </summary>
        public long MaxCouponsPerUser { get; set; }
        /// <summary>
        /// 可用开始时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime AvailableBeginTime { get; set; }
        /// <summary>
        /// 可用结束时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime AvailableEndTime { get; set; }
        /// <summary>
        /// 批次激活开启时间
        /// </summary>
        public DateTime StartTime { get; set; }
        /// <summary>
        /// 批次永久停止时间
        /// </summary>
        public DateTime StopTime { get; set; }
        /// <summary>
        /// 是否已执行过期退
        /// </summary>
        public ExecuteStatus OverdueReturnType { get; set; }
        /// <summary>
        /// 微信方核销商户号
        /// </summary>
        public List<string> Merchants { get; set; }
        /// <summary>
        /// 核销商户版本号
        /// </summary>
        public long VersionId { get; set; }


        #region 通用字段
        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        ///记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        ///创建人
        /// </summary>
        public string CreateName { get; set; }

        /// <summary>
        ///最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string UpdateName { get; set; }
        #endregion
    }
}
