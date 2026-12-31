using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.ActivityEntity
{
    /// <summary>
    /// 取消收藏日志记录表
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class ActivityFavoriteCancelLog : IAutoIncr<long>
    {
        /// <summary>
        /// 自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 活动ID
        /// </summary>
        public long ActivityID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 取消收藏时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CancelTime { get; set; }

        public ActivityFavoriteCancelLog()
        {
            CancelTime = DateTime.Now;
        }
    }
}