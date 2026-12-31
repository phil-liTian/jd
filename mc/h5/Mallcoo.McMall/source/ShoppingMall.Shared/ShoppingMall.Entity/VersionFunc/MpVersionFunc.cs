using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.VersionFunc
{
    /// <summary>
    /// mp后台版本控制 未使用 2020/07/28 （可删）
    /// </summary>
    [BsonIgnoreExtraElements]
    public class MpVersionFunc : Repository.IEntity.IEntity<string>
    {
        [BsonRepresentation(BsonType.ObjectId)]
        [BsonId]
        public string ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 功能点
        /// </summary>
        public MpFuncEnum Func { get; set; }
    }
}
