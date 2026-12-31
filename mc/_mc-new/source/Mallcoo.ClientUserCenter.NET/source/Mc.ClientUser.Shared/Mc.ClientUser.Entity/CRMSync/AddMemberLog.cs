using Mc.ClientUser.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Entity.CRMSync
{
    /// <summary>
    /// 异步会员生成操作日志
    /// </summary>
    [BsonIgnoreExtraElements]
    public class AddMemberLog : IAutoIncr<long>
    {
        /// <summary>
        /// 编号
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        public long addMemberID { get; set; }

        public long MallID { get; set; }
        /// <summary>
        /// 操作日志
        /// </summary>
        public string Message { get; set; }

        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 同步次数
        /// </summary>
        public int SyncTimes { get; set; }
        /// <summary>
        /// 异步开卡状态
        /// </summary>
        public SyncState SyncState { get; set; }

        public AddMemberLog()
        {
            CreateTime = DateTime.Now;
        }
    }
}
