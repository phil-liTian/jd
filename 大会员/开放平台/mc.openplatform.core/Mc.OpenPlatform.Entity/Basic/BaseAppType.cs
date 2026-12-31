using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.Entity
{
    /// <summary>
    /// 基础应用类型
    /// </summary>
    [BsonIgnoreExtraElements]
    public class BaseAppType : IAutoIncr<long>
    {
        /// <summary>
        /// 应用类型ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 应用类型名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 创建人ID
        /// </summary>
        public long CreateID { get; set; }

        /// <summary>
        /// 创建人名称
        /// </summary>
        public string CreateName { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 最后修改人ID
        /// </summary>
        public long UpdateID { get; set; }

        /// <summary>
        /// 最后修改人名称
        /// </summary>
        public string UpdateName { get; set; }

        /// <summary>
        /// 最后修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public Mc.Mall.Enum.Status? State { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public BaseAppType()
        {
            State= Mall.Enum.Status.Normal;
        }
    }
}
