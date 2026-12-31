using Mc.PayCenter.Enum;
using Mc.PayCenter.Enum.Apply;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;

namespace Mc.PayCenter.Entity
{
    /// <summary>
    /// 分账接收方支付账号
    /// </summary>
    [BsonIgnoreExtraElements]
    public class SharingReceiverPayAccount : IEntity<string>
    {
        [BsonId]
        public string ID { get; set; }
        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallId { get; set; }
        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopId { get; set; }

        /// <summary>
        /// 支付中心商户支付账号Id
        /// </summary>

        public long MchId { get; set; }
        /// <summary>
        ///渠道商编
        /// </summary>
        public string MchNum { get; set; }
        /// <summary>
        /// 支付渠道
        /// </summary>
        public int Channel { get; set; }
        /// <summary>
        /// appid
        /// </summary>
        public string AppId { get; set; }
        /// <summary>
        /// 应用类型（交易中心）
        /// </summary>
        public int PayTarget { get; set; }
        /// <summary>
        /// 渠道账号扩展信息
        /// </summary>
        public MongoDB.Bson.BsonDocument AccountExt { get; set; }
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
        /// <summary>
        /// 状态
        /// </summary>
        public ReceiverActiveState Status { get; set; }
    }


    /// <summary>
    /// 电商收付通分账接收方扩展信息
    /// </summary>
    public class WxPayNewShareReceiverExt
    {
        /// <summary>
        /// 分账接收方账号
        /// </summary>
        public string MchNum{ get; set; }
        /// <summary>
        /// 分账接收方名称
        /// </summary>
        public string MchName { get; set; }

        /// <summary>
        /// 接收方类型
        /// </summary>
        public ReceiversType Type { get; set; }

        /// <summary>
        /// 与分账方的关系类型，默认PLATFORM：平台
        /// </summary>
        public ReceiversRelationType RelationType { get; set; }
    }
}
