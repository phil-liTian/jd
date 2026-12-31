using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Entity
{
    /// <summary>
    /// 带参二维码-投放点变更记录
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class PQRLocationLog : IEntity<string>
    {
        /// <summary>
        /// ID
        /// </summary>
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        [BsonId]
        public string ID { get; set; }

        /// <summary>
        /// 二维码使用场景ID（商场入口处；大厅；中庭等）
        /// </summary>
        public string SceneID { get; set; }

        /// <summary>
        /// 场景名称
        /// </summary>
        public string Scene { get; set; }
        /// <summary>
        /// 投放点ID
        /// </summary>
        public long LocationID { get; set; }
        /// <summary>
        /// 新投放点名称
        /// </summary>
        public string Location { get; set; }
        /// <summary>
        /// 老投放点名称
        /// </summary>
        public string LocationOld { get; set; }

        /// <summary>
        ///商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        ///商场
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        ///最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }

        public PQRLocationLog()
        {
            UpdateTime = DateTime.Now;
        }
    }
}
