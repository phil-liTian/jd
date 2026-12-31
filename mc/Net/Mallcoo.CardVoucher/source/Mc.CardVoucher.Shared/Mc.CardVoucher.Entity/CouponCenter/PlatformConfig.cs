using Mc.CardVoucher.Enum;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.Entity
{
    /// <summary>
    /// 券模块支持能力配置
    /// </summary>
    [BsonIgnoreExtraElements]
    public class PlatformConfig : IEntity<string>
    {
        /// <summary>
        /// 自动增长列
        /// </summary>
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 券平台类别
        /// </summary>
        public PlatformType PlatformType { get; set; }

        /// <summary>
        /// 标准类型
        /// </summary>
        public StandardType StandardType { get; set; }

        /// <summary>
        /// 支持的商场ID集合【仅定制平台有值】
        /// </summary>
        public List<long> MallIDList { get; set; }
    }
}
