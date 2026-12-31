using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using Mc.MPUserIdentity.Enum;

namespace Mc.MPUserIdentity.Entity
{
    /// <summary>
    /// 站点
    /// </summary>
    [BsonIgnoreExtraElements]
    public class Site : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        
        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 域名
        /// </summary>
        public string DomainName { get; set; }

        /// <summary>
        /// 创建人ID
        /// </summary>
        public long? CreatorID { get; set; }
        
        /// <summary>
        /// 创建日期
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreatTime { get; set; }

        /// <summary>
        /// 修改人ID
        /// </summary>
        public long? UpdatorID { get; set; }

        /// <summary>
        /// 修改人名称
        /// </summary>
        public string Updator { get; set; }

        /// <summary>
        /// 更新日期(数据同步依赖字段)
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }
        
        /// <summary>
        /// 构造函数
        /// </summary>
        public Site()
        {
            UpdateTime = DateTime.Now;
            CreatTime = DateTime.Now;
            Status = Status.Normal;
        }
    }
}
