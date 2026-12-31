using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Repository.IEntity;
using MongoDB.Bson.Serialization.Attributes;
using Mc.Mall.Enum;
using Mc.Custom.Enum.MallExtentionConfig;

namespace Mc.Custom.Entity.MallExtentionConfig
{

    /// <summary>
    /// 商场扩展信息配置表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class MallExtentionConfig : IEntity<string>
    {
        /// <summary>
        /// 主键
        /// </summary>
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        [BsonId]
        public string ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        ///商场名称
        /// </summary>
        public string MallName { get; set; }
         
        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        ///名称 - Key
        /// </summary>
        public string ConfigKey { get; set; }

        /// <summary>
        /// 值 - Value
        /// </summary>
        public string ConfigValue { get; set; }

        /// <summary>
        ///描述
        /// </summary>
        public string Description { get; set; }
        /// <summary>
        /// 值 - Value 的格式化类型
        /// </summary>
        public MallExtentionConfigValueType ValueType { get; set; } = MallExtentionConfigValueType.Text;

        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        /// 最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        /// 修改人
        /// </summary>
        public string Updator { get; set; }

    }
}
