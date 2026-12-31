using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Entity
{
    [BsonIgnoreExtraElements]
    public class UserDataSource : IEntity<string>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public string ID { get; set; }
        public long MallID { get; set; }
        public long UserID { get; set; }

        public int DataSource { get; set; }
    }
}
