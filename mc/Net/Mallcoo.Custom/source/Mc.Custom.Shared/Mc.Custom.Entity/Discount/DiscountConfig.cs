using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.Discount
{
    /// <summary>
    /// 自定义会员卡等级折扣率配置 配置——云上方舟
    /// 
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class DiscountConfig : IAutoIncr<long>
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
        /// 卡等级对应折扣信息
        /// </summary>
        public List<CardDiscountConfig> CardDiscountList { get; set; }

        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 创建人ID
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

    }

    /// <summary>
    /// 卡等级对应折扣信息
    /// </summary>
    [BsonIgnoreExtraElements]
    public class CardDiscountConfig
    {

        public long CardID { get; set; }

        /// <summary>
        /// 卡标题
        /// </summary>
        public string CardTitle { get; set; }

        /// <summary>
        /// 卡Code
        /// </summary>
        public string CardCode { get; set; }

        /// <summary>
        /// 等级
        /// </summary>
        public int CardLevel { get; set; }

        /// <summary>
        /// 折扣
        /// </summary> 
        public float CardDiscount { get; set; } = 10;

        /// <summary>
        /// 卡等级对应 选择折扣 商户
        /// </summary>
        public List<ApprovalShop> ApprovalShopList { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        //public CardDiscountConfig()
        //{
        //    CardDiscount = 10;
        //}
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
