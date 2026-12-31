using Mc.Custom.Enum;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.Community
{
    /// <summary>
    /// 新天地-话题
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class Topic : LBaseMPEntity
    {
        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 简介
        /// </summary>
        public string  Desc { get; set; }
        /// <summary>
        /// 缩略图
        /// </summary>
        public string SmallImage { get; set; }
        /// <summary>
        /// 背景图
        /// </summary>
        public string BackGroundImage { get; set; }
        /// <summary>
        /// 话题参与数
        /// </summary>
        public long JoinCount { get; set; }
        /// <summary>
        /// 话题参与数基数
        /// </summary>
        public long BaseJoinCount { get; set; }
        /// <summary>
        /// 开始时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime StartTime { get; set; }
        /// <summary>
        /// 结束时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime EndTime { get; set; }
        /// <summary>
        /// 权重
        /// </summary>
        public long Rank { get; set; }
        /// <summary>
        /// 在线状态
        /// </summary>
        public OnLineStatus Status { get; set; } = OnLineStatus.OnLine;
    }
}
