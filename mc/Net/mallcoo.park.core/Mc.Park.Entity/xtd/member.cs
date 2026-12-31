using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Entity
{
    /// <summary>
    /// 新天地 会员 刷数据使用
    /// </summary>
    [BsonIgnoreExtraElements]
    public class member : IEntity<string>
    {
        [BsonId]
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        public string ID { get; set; }

        public int member_id { get; set; }
        public string login { get; set; }
        public string first_name { get; set; }
        public string mobile { get; set; }
    }
}
