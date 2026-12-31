using Mc.Content.Enum.Ads;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Content.Entity.Ads
{
    /// <summary>
    /// 浮标广告
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class AdsBuoy : IAutoIncr<long>
    {
        /// <summary>
        /// 自增ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 是否展示
        /// </summary>
        public bool IsShow { get; set; } = false;
        /// <summary>
        /// 展示环境
        /// </summary>
        public List<int> ShowEnvironment { get; set; }
        /// <summary>
        /// 展示位置
        /// </summary>
        public List<int> ShowLocation { get; set; }
        /// <summary>
        /// 浮标图片
        /// </summary>
        public string Photo { get; set; }
        /// <summary>
        /// 跳转链接ID
        /// </summary>
        public long SysfunctionResID { get; set; }
        /// <summary>
        /// 创建人ID（上传者）
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        /// 创建人（上传者）
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        ///  修改人ID 
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        /// 修改人
        /// </summary>
        public string Updator { get; set; }

        /// <summary>
        /// 修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Desc { get; set; }



    }
}
