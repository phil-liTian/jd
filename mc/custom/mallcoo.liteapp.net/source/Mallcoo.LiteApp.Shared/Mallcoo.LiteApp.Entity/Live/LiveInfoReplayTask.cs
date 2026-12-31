using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Entity
{
    [BsonIgnoreExtraElements]
    public class LiveInfoReplayTask : BaseEntity, IAutoIncr<long>
    {
        /// <summary>
        /// ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        public string AppId { get; set; }

        /// <summary>
        /// 房间Id
        /// </summary>
        public long RoomId  {get;set;}

        /// <summary>
        ///下次执行时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime NextExecuteTime { get; set; }

        public int RetryCount { get; set; }

    }
    
}
