using Mallcoo.Lib.Enum;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.Other
{
    /// <summary>
    /// 邀请好友分享配置
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ShareConfig : BaseEntity, Repository.IEntity.IAutoIncr<long>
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
        /// 分享标题设置
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// 分享内容
        /// </summary>
        public string Content { get; set; }

        /// <summary>
        /// 分享图片
        /// </summary>
        public string Photo { get; set; }
        
        /// <summary>
        /// 数据状态
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        /// 构造
        /// </summary>
        public ShareConfig() {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            Status = Status.Normal;
        }

    }
}
