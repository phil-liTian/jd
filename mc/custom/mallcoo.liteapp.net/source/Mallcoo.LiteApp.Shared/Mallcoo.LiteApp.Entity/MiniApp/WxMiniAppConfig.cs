using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Entity
{
    public class WxMiniAppConfig : IAutoIncr<long>
    {
        /// <summary>
        /// ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        public long MallID { get; set; }

        public int Status { get; set; }

        public DateTime CreateTime { get; set; }

        public long CreatorID { get; set; }

        public string Creator { get; set; }

        public DateTime UpdateTime { get; set; }

        public long UpdatorID { get; set; }

        public string Updator { get; set; }

        public string AppID { get; set; }

        public string AppSecrect { get; set; }

    }
}
