using Mc.PayCenter.Entity.Pay;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;

namespace Mc.PayCenter.Entity.App
{
    /// <summary>
    /// 商场账号
    /// </summary>
    [BsonIgnoreExtraElements]
    public class MallAccount : IEntity<long>
    {
        /// <summary>
        /// 商场Id
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 商场名
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 商场支付账号
        /// </summary>
        public PayAccountGroup PayAccount { get; set; }
        /// <summary>
        /// 操作人Id
        /// </summary>
        public long UpdateUserId { get; set; }
        /// <summary>
        /// 操作人名字
        /// </summary>
        public string UpdateUserName { get; set; }
        /// <summary>
        /// 使用支付宝开放平台（老版本App使用的是支付宝合作商户）
        /// //todo 后台增加修改界面
        /// </summary>
        public bool UseAlipayOpen { get; set; }
        /// <summary>
        /// 操作时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }
    }
}
