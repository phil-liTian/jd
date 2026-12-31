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
    /// 车场C端用户记录
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class ParkUserOperateLog : IEntity<string>
    {
        /// <summary>
        /// ID
        /// </summary>
        [BsonId]
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 商场的ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 相关数据ID
        /// </summary>
        public string RefID { get; set; }

        /// <summary>
        /// 上次数据
        /// </summary>
        public string OldContent { get; set; }

        /// <summary>
        /// 当前内容
        /// </summary>
        public string NewContent { get; set; }

        /// <summary>
        /// 操作实体名称
        /// </summary>
        public string Method { get; set; }

        /// <summary>
        /// 操作人
        /// </summary>
        public string OpeprateName { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

    }

}

