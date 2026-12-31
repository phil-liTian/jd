using Mc.PayCenter.Enum;
using Mc.PayCenter.Enum.Apply;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Entity.Apply
{
    /// <summary>
    /// 商户进件材料
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ShopApplymentData : IEntity<string>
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
        /// 进件渠道
        /// </summary>
        public ApplyChannelType ApplyChannel { get; set; }

        /// <summary>
        /// 渠道扩展信息
        /// </summary>
        public MongoDB.Bson.BsonDocument ChannelExtData { get; set; }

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

    /// <summary>
    /// 商圈收付通扩展数据
    /// </summary>
    public class WxBusinessCircleExtData
    {
        /// <summary>
        /// 分账类型
        /// </summary>
        public ProfitShareType ProfitShareType { get; set; }

        /// <summary>
        /// 接收方类型
        /// </summary>
        public ReceiversType Type { get; set; }

        /// <summary>
        /// 接收方账号类型是MERCHANT_ID时，是商户号。类型是PERSONAL_OPENID时，是个人openid
        /// </summary>
        public string account { get; set; }
        /// <summary>
        /// 接收方名称，当type为MERCHANT_ID时，接收方名称是商户全称。
        /// </summary>
        public string name { get; set; }

        /// <summary>
        /// 与分账方的关系类型，默认PLATFORM：平台
        /// </summary>
        public ReceiversRelationType RelationType { get; set; }
    }
}
