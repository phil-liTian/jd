using Mallcoo.LiteApp.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Entity
{
    /// <summary>
    /// 配置
    /// </summary>
    [BsonIgnoreExtraElements]
    public class Config : BaseEntity, IAutoIncr<long>
    {
        /// <summary>
        /// 配置ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 描述
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 配置文件内容
        /// </summary>
        public string ExtJson { get; set; }

        /// <summary>
        /// 从配置文件中抓取的自定义参数
        /// </summary>
        public string Params { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public State State { get; set; }
    }
}
