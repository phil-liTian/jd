using MongoDB.Bson.Serialization.Attributes;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;

namespace ShoppingMall.Entity.Other
{
    /// <summary>
    /// 积分商城的商户营销配置
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ShopMarketingConfig : Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        /// 自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        ///商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 是否开启会员等级折扣（默认false：不开启）
        /// </summary>
        public bool IsOpenCLDiscount { get; set; }

        /// <summary>
        /// 会员卡级折扣率配置集合
        /// </summary>
        public List<CardLevelDRConfig> CardLevelDRConfigList { get; set; }

        #region other
        /// <summary>
        /// 创建者
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        /// 创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreatorTime { get; set; }

        /// <summary>
        /// 修改者
        /// </summary>
        public string Updater { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public long UpdaterID { get; set; }

        /// <summary>
        /// 修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdaterTime { get; set; }
        #endregion
    }

    #region 会员卡级折扣率配置
    /// <summary>
    /// 会员卡级折扣率配置
    /// </summary>
    public class CardLevelDRConfig
    {
        /// <summary>
        /// 会员等级级标识ID
        /// </summary>
        public string CardLevelID { get; set; }

        /// <summary>
        /// 会员等级标识描述
        /// </summary>
        public string CardLevelDesc { get; set; }

        /// <summary>
        /// 折扣率【0.01 - 0.99】
        /// </summary>
        public double DiscountRate { get; set; }

        /// <summary>
        /// 会员卡类别【商场基础会员、付费会员】
        /// </summary>
        public MembershipType MembershipType { get; set; }
    }
    #endregion
}
