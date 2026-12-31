using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;

namespace Mc.ClientUser.Entity
{
    /// <summary>
    /// 短信发码日额（Mongo，库 SP_UserCenter，集合名默认 SmsSendDayQuota）。
    /// 决策：_id 自然键 {MallID}:{Mobile}:{yyyyMMdd}，避免自增序列成为发码热点；
    /// ExpireAt 仅 TTL 删除，限额只认 Day+Count。
    /// </summary>
    [BsonIgnoreExtraElements]
    public class SmsSendDayQuota : IEntity<string>
    {
        [BsonId]
        public string ID { get; set; }

        public long MallID { get; set; }

        public string Mobile { get; set; }

        /// <summary>
        /// 业务日 yyyyMMdd（本地自然日，0 点分割）
        /// </summary>
        public int Day { get; set; }

        public int Count { get; set; }

        /// <summary>
        /// TTL 删除时间：业务日结束后次日 02:00～06:00 打散（见 SmsSendDayQuotaBusiness.CalculateExpireAt）
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ExpireAt { get; set; }

        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }
    }
}
