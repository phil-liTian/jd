using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity
{
    [BsonIgnoreExtraElements]
    public class MallConfigHistory : Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        /// 自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        public MallConfig MallConfig { get; set; }

        /// <summary>
        ///  创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 创建者
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public long CreatorID { get; set; }
        
        /// <summary>
        /// 同步信息
        /// </summary>
        public string SyncMessage { get; set; }

        public MallConfigHistory()
        {
            this.CreateTime = DateTime.Now;
        }
    }
}
