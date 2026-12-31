using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity
{
    /// <summary>
    /// 车牌号生成器
    /// </summary>
    [BsonIgnoreExtraElements]
    public class GenPlateNo : Repository.IEntity.IEntity<string>
    {
        /// <summary>
        ///主键
        /// </summary>
        [BsonRepresentation(BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 商场id
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 前缀-虚
        /// </summary>
        public string Prex { get; set; } = "虚";

        /// <summary>
        /// 首位字母 65-90
        /// </summary>
        public int FirstChar { get; set; } = 65;

        /// <summary>
        /// 值 最大值 99999
        /// </summary>
        public long IncrementID { get; set; }
    }
}
