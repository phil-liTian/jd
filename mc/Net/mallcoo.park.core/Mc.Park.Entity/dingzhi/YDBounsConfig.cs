using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Park.Entity
{
    /// <summary>
    /// 中国移动 积分权益 配置表
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class YDBounsConfig : IEntity<string>
    {
        /// <summary>
        /// ID
        /// </summary>
        [BsonId]
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 渠道来源
        /// </summary>
        public string ChannelSource { get; set; }

        /// <summary>
        /// 合作者标识
        /// </summary>
        public string PartnerId { get; set; }

        /// <summary>
        /// 32位密钥
        /// </summary>
        public string PartnerSecret { get; set; }

        /// <summary>
        /// 标题配置
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// 规则明细
        /// </summary>
        public string RuleContent { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 创建人ID
        /// </summary>
        public long CreateID { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        ///  修改人
        /// </summary>
        public string UpdateName { get; set; }

        /// <summary>
        /// 修改人ID
        /// </summary>
        public long UpdateID { get; set; }
    }
}
