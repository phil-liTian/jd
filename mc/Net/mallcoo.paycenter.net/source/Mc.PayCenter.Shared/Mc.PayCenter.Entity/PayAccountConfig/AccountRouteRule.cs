
using System;
using System.Collections.Generic;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;

namespace Mc.PayCenter.Entity.PayAccountConfig
{
    /// <summary>
    /// 支付账户路由规则
    /// </summary>
    [BsonIgnoreExtraElements]
    public class AccountRouteRule:IAutoIncr<long>
    {
        /// <summary>
        /// 自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 规则名称
        /// </summary>
        public string RuleName { get; set; }
        /// <summary>
        /// 应用ID
        /// </summary>
        public int AppId { get; set; }
        /// <summary>
        /// 商场名称
        /// </summary>
        public string AppName { get; set; }

        /// <summary>
        /// 规则参数
        /// </summary>
        public Dictionary<string, string> Paramers { get; set; }
        /// <summary>
        /// 创建用户ID
        /// </summary>
        public long CreateUserId { get; set; }
        /// <summary>
        /// 创建者姓名
        /// </summary>
        public string Creator { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 更新时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }
        /// <summary>
        /// 更新者用户ID
        /// </summary>
        public long UpdateUserId { get; set; }
        /// <summary>
        /// 更新者姓名
        /// </summary>
        public string UpdatorName { get; set; }

        public AccountRouteRule()
        {
            Paramers=new Dictionary<string, string>();
        }
    }
}
