using Mc.PayCenter.Entity.Pay;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;

namespace Mc.PayCenter.Entity.App
{
    /// <summary>
    /// 商场应用账号
    /// </summary>
    [BsonIgnoreExtraElements]
    public class MallAppAccount : IEntity<string>
    {
        /// <summary>
        /// 标识
        /// </summary>
        [BsonId]
        public string ID { get; set; }
        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallId { get; set; }
        /// <summary>
        /// 商场名
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 应用编号
        /// </summary>
        public int AppId { get; set; }
        /// <summary>
        /// 启用
        /// </summary>
        public bool Enabled { get; set; }
        /// <summary>
        /// 使用自定义支付账号，默认使用商场支付账号
        /// </summary>
        public bool CustomPayAccount { get; set; }
        /// <summary>
        /// 支付账号
        /// </summary>
        public PayAccountGroup PayAccount { get; set; }
        /// <summary>
        /// 商场支付账号
        /// </summary>
        public PayAccountGroup MallAccount { get; set; }

        /// <summary>
        /// 操作人Id
        /// </summary>
        public long UpdateUserId { get; set; }
        /// <summary>
        /// 操作人名字
        /// </summary>
        public string UpdateUserName { get; set; }
        /// <summary>
        /// 操作时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }
        /// <summary>
        /// 版本号
        /// </summary>
        public int Version { get; set; }

        public MallAppAccount()
        {
            Version = 1;
            CustomPayAccount = false;
        }
    }
}
