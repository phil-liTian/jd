using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Entity
{
    /// <summary>
    /// 轻用户
    /// </summary>
    [BsonIgnoreExtraElements]
 
    public class LightUser : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 数据来源
        /// </summary>
        public DataSource AppType { get; set; }
        /// <summary>
        /// APP唯一码
        /// </summary>
        public string APPUUID { get; set; }
        /// <summary>
        ///轻UID
        /// </summary>
        public string LightUID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 更新时间
        /// </summary>
        public DateTime UpdateTime { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }

        public LightUser()
        {
            Status = Status.Normal;
            UpdateTime = DateTime.Now;
            CreateTime = DateTime.Now;
        }



    }
}
