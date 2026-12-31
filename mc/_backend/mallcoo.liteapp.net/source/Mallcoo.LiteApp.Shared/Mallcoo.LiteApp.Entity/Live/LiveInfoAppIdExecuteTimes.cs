using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Entity
{
    /// <summary>
    /// 直播间任务执行表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class LiveInfoAppIdExecuteTimes : BaseEntity, IAutoIncr<string>
    {
        /// <summary>
        /// 主键ID
        /// </summary>
        //[BsonId]
        public string ID { get; set; }

        /// <summary>
        /// 小程序AppId
        /// </summary>
        public string AppId { get; set; }

        /// <summary>
        /// 执行次数
        /// </summary>
        public int ExecuteTimes { get; set; }

        /// <summary>
        /// 执行时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ExecuteDate { get; set; }

    }
}
