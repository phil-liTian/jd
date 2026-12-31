using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;

namespace Mc.ClientUser.Entity
{

    [BsonIgnoreExtraElements]
    public class MallCardThird : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        public long MallID { get; set; }
        public long UserID { get; set; }
        public long MallCardID { get; set; }
        public DateTime LastUpdateTime { get; set; }
        public DateTime CreateTime { get; set; }
        public MallCardThird()
        {
            CreateTime = DateTime.Now;
            LastUpdateTime = DateTime.Now;
        }
    }
}
