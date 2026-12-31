using Mc.Settlement.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;

namespace Mc.Settlement.Entity
{
    /// <summary>
    /// 服务商账号信息
    /// </summary>
    [BsonIgnoreExtraElements]
    public class PlatformAccount : IAutoIncr<long>
    {
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 平台类型1：微信（微信服务上信息从支付中心获取），2：京东，3：销控系统
        /// </summary>        
        public int Platform { get; set; }
        /// <summary>
        /// 平台渠道
        /// </summary>       
        public int Channel { get; set; }

        /// <summary>
        /// 平台渠道名称:
        /// </summary>       
        public string ChannelName { get; set; }

        /// <summary>
        /// 服务商账号
        /// </summary>      
        public string MchNo { get; set; }
        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        ///最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }
        public PlatformAccount()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            Status = Status.Normal;
        }
    }
}
