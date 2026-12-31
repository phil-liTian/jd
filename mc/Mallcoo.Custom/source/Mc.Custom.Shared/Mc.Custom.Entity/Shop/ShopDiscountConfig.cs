using Mc.Custom.Enum.Shop;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.Shop
{
    /// <summary>
    /// 商户折扣配置
    /// </summary>
    public class ShopDiscountConfig : LBaseMPEntity
    {
        //public long RuleID { get; set; }
        /// <summary>
        /// 规则名称
        /// </summary>
        public string RuleName { get; set; }
        /// <summary>
        /// 规则生效时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime StartTime { get; set; }
        /// <summary>
        /// 规则失效时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime EndTime { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        public ShopDiscountConfigStatus Status { get; set; }

        /// <summary>
        /// 各会员卡等级配置
        /// </summary>
        public List<ShopDiscountConfigMallCardTypeItemModel> MallCardTypeDiscountList { get; set; }
        /// <summary>
        /// 商户ID集合
        /// </summary>
        public List<long> ShopIDs { get; set; }
    }

    public class ShopDiscountConfigMallCardTypeItemModel
    {
        /// <summary>
        /// 会员卡类型ID
        /// </summary>
        public long MallCardTypeID { get; set; }
        /// <summary>
        /// 折扣
        /// </summary>
        public double Discount { get; set; }
    }
}
