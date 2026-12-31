using Mc.PayCenter.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Entity
{
    /// <summary>
    /// 商户进件账号配置关联表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ShopApplyConfigRelation : IEntity<string>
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
        /// 账号配置Id
        /// </summary>
        public long ApplyConfigId { get; set; }
        /// <summary>
        /// 进件大类，现在有微信以及京东聚合
        /// </summary>
        public ApplyCategories ApplyCategories { get; set; }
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
        /// 是否删除
        /// </summary>
        public bool IsDel { get; set; }
    }
}
