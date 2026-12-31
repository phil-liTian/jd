using Mc.PayCenter.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;

namespace Mc.PayCenter.Entity
{
    /// <summary>
    /// 商户进件记录表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ShopApplyRecord : IEntity<string>
    {
        [BsonId]
        public string ID { get; set; }
        /// <summary>
        /// 商场
        /// </summary>
        public long MallId { get; set; }
        /// <summary>
        /// 账号Id
        /// </summary>
        public long ShopAccountId { get; set; }
        /// <summary>
        /// 商户Id
        /// </summary>
        public long ShopId { get; set; }
        /// <summary>
        /// 进件状态
        /// </summary>
        public ApplyMentStatus ApplyMentStatus { get; set; }
        /// <summary>
        /// 商户简称
        /// </summary>
        public string ShopShortName { get; set; }

        /// <summary>
        /// 商户名称（冗余）
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 账号类型（冗余）
        /// </summary>
        public MerchantAccountType AccountType { get; set; }
        /// <summary>
        /// 渠道商户号（冗余）
        /// </summary>
        public string ChannelMerchantNum { get; set; }

        /// <summary>
        /// 渠道店铺号（冗余）
        /// </summary>
        public string ChannelShopNum { get; set; }

        /// <summary>
        /// 渠道结算编号（冗余）
        /// </summary>
        public string ChannelSettleNum { get; set; }

        /// <summary>
        /// 渠道商编（冗余）
        /// </summary>
        public string ChannelMchId { get; set; }
        /// <summary>
        /// 主体类型
        /// </summary>
        public int OrganizationType { get; set; }
        /// <summary>
        /// 进件渠道
        /// </summary>
        public ApplyChannelType ApplyChannel { get; set; }

        /// <summary>
        /// 操作时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }
        /// <summary>
        /// 操作人
        /// </summary>
        public string Updator { get; set; }
        /// <summary>
        /// 操作人Id
        /// </summary>
        public long UpdatorId { get; set; }
    }
}
