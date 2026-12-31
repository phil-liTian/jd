using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.Other
{
    /// <summary>
    /// 开卡事件 记录 
    /// </summary>
    [BsonIgnoreExtraElements]
    public class UserMallCardRecord:BaseEntity, Repository.IEntity.IAutoIncr<long>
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
        /// 用户UID[为0表示未绑定猫酷用户]
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// BusinessSourceData
        /// </summary>
        public string BusinessSourceData { get; set; }

        /// <summary>
        /// 业务来源ID{开放平台：1,电商：3}
        /// </summary>
        public int BusinessSourceID { get; set; }

        /// <summary>
        /// 邀请成功时间
        /// </summary>
        public DateTime InviteTime { get; set; }

        public UserMallCardRecord() {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
        }
    }
}
