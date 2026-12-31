using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Entity.PayAccountConfig
{
    /// <summary>
    /// 商场保证金配置
    /// </summary>
    [BsonIgnoreExtraElements]
    public class PayDepositConfig : IEntity<long>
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
        /// 保证金
        /// </summary>
        public decimal DepositAmount { get; set; }

        /// <summary>
        /// 版本号
        /// </summary>
        public int Version { get; set; }
        /// <summary>
        /// 操作人ID
        /// </summary>
        public long UpdaorUserId { get; set; }
        /// <summary>
        /// 最后修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }
        /// <summary>
        /// 操作人名字
        /// </summary>
        public string Updator { get; set; }
    }
}
