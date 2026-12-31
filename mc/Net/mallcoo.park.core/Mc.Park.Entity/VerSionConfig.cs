using Mc.Park.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Entity
{
    /// <summary>
    /// 版本配置
    /// </summary>
    [BsonIgnoreExtraElements]
    public class VerSionConfig : IEntity<string>
    {
        /// <summary>
        /// ID
        /// </summary>
        [BsonId]
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// MallID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 版本
        /// </summary>
        public VerSionNumber VerSion { get; set; }

        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        ///记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        ///创建人
        /// </summary>
        public string Creator { get; set; }
        /// <summary>
        /// 订单开启Es
        /// </summary>

        public bool OpenEs { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public VerSionConfig() { }

        /// <summary>
        /// 构造函数
        /// </summary>
        public VerSionConfig(long mallID)
        {
            MallID = mallID;
            CreateTime = DateTime.Now;
            VerSion = VerSionNumber.VerSion_2;
        }

        /// <summary>
        /// 构造函数
        /// </summary>
        public VerSionConfig(long mallID, VerSionNumber verSion, string creator, long creatorID, bool openEs = false)
        {
            MallID = mallID;
            CreateTime = DateTime.Now;
            VerSion = verSion;
            CreatorID = creatorID;
            Creator = creator;
            OpenEs = openEs;
        }
    }
}
