using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.OpenPlatform
{
    [BsonIgnoreExtraElements]
    public class AppKey : IAutoIncr<long>
    {
        /// <summary>
        /// 主键ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        public long DevID { get; set; }
        public long ProjectID { get; set; }
        public List<string> AppIDList { get; set; }
        public string PrivateKey { get; set; }
        public string PublicKey { get; set; }
        public bool IsTemporary { get; set; }
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime EndTime { get; set; }
        public long AnnulID { get; set; }
        public string AnnulName { get; set; }
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime AnnulTime { get; set; }
    }
}
